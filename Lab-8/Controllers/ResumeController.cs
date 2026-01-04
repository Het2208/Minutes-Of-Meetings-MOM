using Microsoft.AspNetCore.Mvc;

namespace Lab_8.Controllers
{
    public class ResumeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
