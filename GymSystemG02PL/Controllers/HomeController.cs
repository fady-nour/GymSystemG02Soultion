using Microsoft.AspNetCore.Mvc;

namespace GymSystemG02PL.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
