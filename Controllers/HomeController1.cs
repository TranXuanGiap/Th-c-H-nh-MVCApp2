using Microsoft.AspNetCore.Mvc;

namespace MyMVCApp.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Xin chào, đây là trang Home - Index";
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Message = "Thông tin về ứng dụng MyMVCApp";
            return View();
        }
    }
}
