using Microsoft.AspNetCore.Mvc;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingController : Controller
    {
        public IActionResult MeetingList()
        {
            return View();
        }
        public IActionResult MeetingAddEdit()
        {
            return View();
        }
    }
}
