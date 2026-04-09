using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration configuration;

        public HomeController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public IActionResult Index()
        {
            DashboardModel model = new DashboardModel();

            string cs = configuration.GetConnectionString("cs");

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("SP_MOM_Dashboard_Counts", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.DepartmentCount = Convert.ToInt32(reader["DepartmentCount"]);
                    model.MeetingTypeCount = Convert.ToInt32(reader["MeetingTypeCount"]);
                    model.MeetingVenueCount = Convert.ToInt32(reader["MeetingVenueCount"]);
                    model.MeetingCount = Convert.ToInt32(reader["MeetingCount"]);
                    model.MeetingMemberCount = Convert.ToInt32(reader["MeetingMemberCount"]);
                    model.MeetingStaffCount = Convert.ToInt32(reader["MeetingStaffCount"]);
                }

                reader.Close();
            }

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}