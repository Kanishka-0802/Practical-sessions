using System.Diagnostics;
using Core_Binding.CustomBindings;
using Core_Binding.Models;
using Microsoft.AspNetCore.Mvc;

namespace Core_Binding.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //check model bindings
        [HttpGet]
        public IActionResult GetDetails([ModelBinder(typeof(CommaSeparatedModel))] List<int> Ids)
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetDates([ModelBinder(typeof(DateRangeModelProvider))] DateRange dtrange)
        {
            return Ok($"From{dtrange.StartDate} to{dtrange.EndDate}");
        }
        public IActionResult Index()
        {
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


//getdates?range=01/01/2025-12/31/2025