using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Controllers
{
    public class ScrollController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
