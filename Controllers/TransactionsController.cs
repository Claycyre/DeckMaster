using DeckMaster.Data;
using DeckMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Manager")]
public class TransactionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TransactionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index(
        string sortOrder,
        string currentFilter,
        string searchString,
        int? pageNumber)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["DateSortParam"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
        ViewData["AmountSortParam"] = sortOrder == "Amount" ? "amount_desc" : "Amount";

        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }

        ViewData["CurrentFilter"] = searchString;

        var transactions = _context.Transactions.AsQueryable();


        if (!String.IsNullOrEmpty(searchString))
        {
            transactions = transactions.Where(t => t.TransactionId.Contains(searchString));
        }

        // 🔽 Sorting
        switch (sortOrder)
        {
            case "date_desc":
                transactions = transactions.OrderByDescending(t => t.TransactionDate);
                break;
            case "Amount":
                transactions = transactions.OrderBy(t => t.Amount);
                break;
            case "amount_desc":
                transactions = transactions.OrderByDescending(t => t.Amount);
                break;
            default:
                transactions = transactions.OrderBy(t => t.TransactionDate);
                break;
        }

        int pageSize = 10;
        return View(PaginatedList<Transaction>.Create(transactions, pageNumber ?? 1, pageSize));
    }
}


