using Microsoft.AspNetCore.Mvc;

namespace Minutes_Of_Meetings.Controllers
{
    public class RegistrationController : Controller
    {
        #region Registration
        public IActionResult Registration()
        {
            return View();
        }
        #endregion
    }
}
