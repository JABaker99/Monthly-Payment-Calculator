using System.Diagnostics;
using BakerPaymentCalculatorP1.Models;
using Microsoft.AspNetCore.Mvc;

// Controllers/HomeController.cs
// Author: Jacob Baker
// Date Started: 08/31/2025
namespace BakerPaymentCalculatorP1.Controllers
{
    /// <summary>
    /// Controller for handling car payment calculations, and input from the home page.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger<HomeController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Restarts from a new CarPaymentModel. Which is a new page with blank inputs.
        /// </summary>
        /// <returns> new CarPaymentModel</returns>
        public IActionResult Index()
        {
            return View(new CarPaymentModel());
        }

        /// <summary>
        /// Handles requests for the Car Payment Calculator form.
        /// If "Calculate" is clicked and the model is valid, it computes the monthly payment.
        /// If "Clear" is clicked, it resets the form fields.
        /// </summary>
        /// <param name="model">The car payment input values.</param>
        /// <param name="submit">The button ("Calculate" or "Clear")</param>
        /// <returns>The updated view with results or cleared fields.</returns>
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

        /// <summary>
        /// Errors this instance.
        /// </summary>
        /// <returns>New error view</returns>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
