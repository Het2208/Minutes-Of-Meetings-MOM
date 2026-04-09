using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // Required for AllowAnonymous
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    [AllowAnonymous] // Important: Prevents the Global Filter from blocking the login page
    public class LoginController : Controller
    {
        private readonly IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(User model)
        {
            if (ModelState.IsValid)
            {
                string sqlConnString = _configuration.GetConnectionString("cs");
                bool isValidUser = false;

                using (var sqlConnection = new SqlConnection(sqlConnString))
                {
                    using (var sqlCommand = new SqlCommand("PR_MOM_User_SelectForLogin", sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@UserName", model.Username);
                        sqlCommand.Parameters.AddWithValue("@Password", model.Password);

                        sqlConnection.Open();
                        using (var reader = sqlCommand.ExecuteReader())
                        {
                            if (reader.HasRows) isValidUser = true;
                        }
                    }
                }

                if (isValidUser)
                {
                    HttpContext.Session.SetString("UserName", model.Username);
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}