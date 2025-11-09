// Controller logic for the Home entity to interact with the database context to perform the operations in the controller methods.
using A2Website.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace A2Website.Controllers
{
    // Controller for the home page 
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        // Constructor
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        // Index action returns the 'Index' view
        public IActionResult Index()
        {
            return View();
        }
        // Privacy action returns the 'Privacy' view
        public IActionResult Privacy()
        {
            return View();
        }
        // Error action
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
