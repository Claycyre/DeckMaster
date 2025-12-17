using DeckMaster.Data;
using DeckMaster.Models;
using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PayPalDemo.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ProductRepo _productRepo;
        private readonly string _clientId = "ClientId";
        private readonly string _clientSecret = "ClientSecret";

        public ShopController(ApplicationDbContext context, ProductRepo productRepo)
        {
            _db = context;
            _productRepo = productRepo;
        }

        // Products listing
        public IActionResult Index()
        {
            IEnumerable<ProductVM> products = _productRepo.GetAllProducts();
            return View("Index", products);
        }

        // Called by PayPal after approval
        public IActionResult Success(string orderId)
        {
            // 1. Get access token
            HttpClient client = new HttpClient();
            var byteArray = Encoding.ASCII.GetBytes($"{_clientId}:{_clientSecret}");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            var tokenResponse = client.PostAsync(
                "https://api-m.sandbox.paypal.com/v1/oauth2/token",
                new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string,string>("grant_type","client_credentials")
                })
            ).Result;

            var tokenJson = tokenResponse.Content.ReadAsStringAsync().Result;
            var tokenElement = JsonSerializer.Deserialize<JsonElement>(tokenJson);
            var accessToken = tokenElement.GetProperty("access_token").GetString();

            // 2. Capture order
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var captureResponse = client.PostAsync(
                $"https://api-m.sandbox.paypal.com/v2/checkout/orders/{orderId}/capture",
                new StringContent("{}", Encoding.UTF8, "application/json")
            ).Result;

            var captureJson = captureResponse.Content.ReadAsStringAsync().Result;
            var result = JsonSerializer.Deserialize<JsonElement>(captureJson);

            // 3. Extract details
            var transactionId = result.GetProperty("id").GetString();
            var capture = result.GetProperty("purchase_units")[0]
                                .GetProperty("payments")
                                .GetProperty("captures")[0];
            var amount = capture.GetProperty("amount").GetProperty("value").GetString();
            var payerName = result.GetProperty("payer").GetProperty("name")
                                  .GetProperty("given_name").GetString()
                            + " " +
                            result.GetProperty("payer").GetProperty("name")
                                  .GetProperty("surname").GetString();

            // 4. Save to DB
            var tx = new Transaction
            {
                TransactionId = transactionId,
                Amount = amount,
                PayerName = payerName,
                TransactionDate = DateTime.UtcNow
            };

            _db.Transactions.Add(tx);
            _db.SaveChanges();

            // 5. Show confirmation
            var model = new PaymentConfirmationVM
            {
                TransactionId = transactionId,
                Amount = amount,
                PayerName = payerName,
                TransactionDate = tx.TransactionDate
            };

            return View("Confirmation", model);
        }

        public IActionResult Cancel()
        {
            return View("Cancel");
        }
    }

    public class PaymentConfirmationVM
    {
        public string TransactionId { get; set; }
        public string Amount { get; set; }
        public string PayerName { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}


