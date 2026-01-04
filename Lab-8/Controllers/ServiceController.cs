using Microsoft.AspNetCore.Mvc;

namespace Lab_8.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
