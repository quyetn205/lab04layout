using Microsoft.AspNetCore.Mvc;

namespace layout129.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Bảng điều khiển";
            return View();
        }
        public IActionResult Dashboard()
        {
            //ViewData["Title"] = "Bảng điều khiển";
            return View();
        }
    }
}
