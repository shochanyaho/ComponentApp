using Microsoft.AspNetCore.Mvc;

namespace ComponentApp.Controllers
{
    public class QRCodeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult QRCreater()
        {
            return View();
        }

        public IActionResult QRReader()
        {
            return View();
        }
    }
}