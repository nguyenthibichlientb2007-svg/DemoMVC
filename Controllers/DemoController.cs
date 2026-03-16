using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Name = "Nguyễn Thị Bích Liên";
            ViewBag.Code = "2521050298";

            return View();
        }
    }
}