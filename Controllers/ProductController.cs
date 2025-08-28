using Microsoft.AspNetCore.Mvc;

namespace MyMVCApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult List()
        {
            ViewBag.Message = "Danh sách sản phẩm";
            return View();
        }

        public IActionResult Detail()
        {
            ViewBag.Message = "Chi tiết sản phẩm";
            return View();
        }
    }
}
