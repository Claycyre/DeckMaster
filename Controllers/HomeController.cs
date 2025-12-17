using Microsoft.AspNetCore.Mvc;
using DeckMaster.ViewModels;
using DeckMaster.Models;


namespace DeckMaster.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult PayPalConfirmation(PayPalConfirmation model)
        {
            return View(model);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
