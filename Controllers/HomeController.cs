using AriaPrint.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HomePageService _homePageService;

        public HomeController(ILogger<HomeController> logger, HomePageService homePageService)
        {
            _logger = logger;
            _homePageService = homePageService;
        }

        public async Task<IActionResult> Index()
        {
            var modelItem = await _homePageService.GetAllLists();
            return View(modelItem);
        }
    }
}