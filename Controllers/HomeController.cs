using AriaPrint.BL;
using AriaPrint.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AriaPrint.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            HomePageService SetModelViewModel = new();
            var Model = await SetModelViewModel.GetAllLists();
            return View(Model);
        }
    }
}