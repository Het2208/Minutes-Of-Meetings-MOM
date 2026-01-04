using Microsoft.AspNetCore.Mvc;

namespace Lab_8.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
