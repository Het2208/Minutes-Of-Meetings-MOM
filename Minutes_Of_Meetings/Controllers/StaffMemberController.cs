using Microsoft.AspNetCore.Mvc;

namespace Minutes_Of_Meetings.Controllers
{
    public class StaffMemberController : Controller
    {
        public IActionResult StaffMemberList()
        {
            return View();
        }
        public IActionResult StaffMemberAddEdit()
        {
            return View();
        }
    }
}
