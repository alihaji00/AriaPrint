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

        [Route("Home/StatusCode")]
        public IActionResult StatusCode(int code)
        {
            Response.StatusCode = code;
            return View(code);
        }

        [Route("Home/Error")]
        public IActionResult Error()
        {
            Response.StatusCode = 500;
            return View();
        }
    }
}