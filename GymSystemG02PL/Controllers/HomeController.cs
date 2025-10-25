using GymSystemG02BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemG02PL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalysticsService _analysticsService;

        public HomeController(IAnalysticsService analysticsService)
        {
            _analysticsService = analysticsService;
        }
        public IActionResult Index()
        {
            var Data = _analysticsService.GetAnalysticsData();
            return View(Data);
        }
    }
}
