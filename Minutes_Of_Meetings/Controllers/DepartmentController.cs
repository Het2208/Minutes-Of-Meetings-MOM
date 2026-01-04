using Microsoft.AspNetCore.Mvc;

namespace Minutes_Of_Meetings.Controllers
{
    public class DepartmentController : Controller
    {
        public IActionResult DepartmentList()
        {
            return View();
        }
        public IActionResult DepartmentAddEdit()
        {
            return View();
        }
    }
}
