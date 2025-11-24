using Microsoft.AspNetCore.Mvc;
using NationalPark_WithAPI_GUI.Models;
using NationalPark_WithAPI_GUI.Models.ViewModel;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using NationalPark_WithAPI_GUI.Utilitry;
using System.Diagnostics;

namespace NationalPark_WithAPI_GUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly INationalParkRepostary _nationalParkRepostary;
        private readonly ITrailRepostary _trailRepostary;
        public HomeController(ILogger<HomeController> logger,
            ITrailRepostary trailRepostary,INationalParkRepostary nationalParkRepostary)
        {
            _logger = logger;
            _trailRepostary = trailRepostary;
            _nationalParkRepostary = nationalParkRepostary;
        }

        public async Task< IActionResult> Index()
        {
            IndexVM indexVM = new IndexVM()
            {
                NationalParkList = await _nationalParkRepostary.GetAllAsync(SD.NationalParkAPIPath),
                TrailList = await _trailRepostary.GetAllAsync(SD.TrailAPIPath)
            };
            return View(indexVM);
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
