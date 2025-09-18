using Microsoft.AspNetCore.Mvc;

namespace day04.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}