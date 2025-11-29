using Microsoft.AspNetCore.Mvc;

namespace ShiftSchedulingSystem.API.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Employee()
        {
            return View();
        }

        public IActionResult Manager()
        {
            return View();
        }
    }
}
