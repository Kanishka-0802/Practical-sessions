using Microsoft.AspNetCore.Mvc;

namespace MVC_Services.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content ("This is Index  Action of Home");
        }
    }
}
