using System.Diagnostics;
using BakerPaymentCalculatorP1.Models;
using Microsoft.AspNetCore.Mvc;

namespace BakerPaymentCalculatorP1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View(new CarPaymentModel());
        }

        [HttpPost]
        public IActionResult Index(CarPaymentModel model, string submit)
        {
            if (submit == "Clear")
            {
                ModelState.Clear();
                return View(new CarPaymentModel());
            }

            if (ModelState.IsValid)
            {
                model.CalculateMonthlyPayment();
            }

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
