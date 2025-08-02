using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB3_BSIT_31Section_RonnelJohn_Vicente.Models;

namespace PRELIM_LAB3_BSIT_31Section_RonnelJohn_Vicente.Controllers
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
            var customerList = new List<Customer>
            {
                new Customer
                {
                    FirstName = "Juan",
                    MiddleName = "S.",
                    LastName = "Dela Cruz",
                    BirthDay = new DateTime(1995, 5, 20),
                    CustomerId = "C001"
                },
                new VipCustomer
                {
                    FirstName = "Maria",
                    MiddleName = "L.",
                    LastName = "Reyes",
                    BirthDay = new DateTime(1990, 3, 15),
                    CustomerId = "VIP100"
                }
            };

            ViewBag.CustomerList = customerList;
            return View();

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
