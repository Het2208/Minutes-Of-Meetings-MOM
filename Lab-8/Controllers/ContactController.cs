using Microsoft.AspNetCore.Mvc;

namespace Lab_8.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
