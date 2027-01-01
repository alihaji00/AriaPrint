using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AriaPrint.Controllers
{
    public class RequestController : Controller
    {
        [Authorize]
        [Route("/SubmitRequest")]
        public IActionResult SubmitRequest()
        {
            return View();
        }
    }
}
