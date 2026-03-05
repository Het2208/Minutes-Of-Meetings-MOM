using Microsoft.AspNetCore.Mvc;
using Minutes_Of_Meetings.Models;

namespace Minutes_Of_Meetings.Controllers
{
    public class LoginController : Controller
    {

        #region Login
        [HttpPost]
        public IActionResult Login(Login model)
        {
            if (!ModelState.IsValid)
            {
                return View("Login", model);
            }
            return RedirectToAction("Index","Home");
        }
        public IActionResult Login()
        {
            return View();
        }
        #endregion
    }
}
