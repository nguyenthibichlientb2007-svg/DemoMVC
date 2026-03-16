using Microsoft.AspNetCore.Mvc;
using DemoMVC.Models;

namespace DemoMVC.Controllers
{
    public class StudentsController : Controller
    {
        public IActionResult Index()
        {
            Student sv = new Student()
            {
                HoTen = "Nguyễn Thị Bích Liên",
                MSV = "2521050298",
                Lop = "DCCTCT67_04A"
            };

            return View(sv);
        }
    }
}