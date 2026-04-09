using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingVenueController : Controller
    {
        private readonly IConfiguration configuration;

        public MeetingVenueController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        #region MeetingVenueList
        [HttpGet]
        public IActionResult MeetingVenueList()
        {
            List<MeetingVenue> list = GetMeetingVenues(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingVenueList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingVenue> list = GetMeetingVenues(searchText);
            return View(list);
        }
        #endregion

        #region GetMeetingVenues
        private List<MeetingVenue> GetMeetingVenues(string searchText)
        {
            List<MeetingVenue> list = new List<MeetingVenue>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection connect = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = "SP_MOM_MeetingVenue_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            if (searchText != null)
                cmd.Parameters.AddWithValue("@SearchText", searchText);
            else
                cmd.Parameters.AddWithValue("@SearchText", DBNull.Value);

            connect.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingVenue m = new MeetingVenue();
                m.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                m.MeetingVenueName = reader["MeetingVenueName"].ToString();
                m.Created = Convert.ToDateTime(reader["Created"]);
                m.Modified = Convert.ToDateTime(reader["Modified"]);
                list.Add(m);
            }

            reader.Close();
            connect.Close();

            return list;
        }
        #endregion

        #region MeetingVenueAddEdit
        [HttpGet]
        public IActionResult MeetingVenueAddEdit(int? id)
        {
            MeetingVenue model = new MeetingVenue();
            string cs = configuration.GetConnectionString("cs");

            if (id > 0)
            {
                SqlConnection connection = new SqlConnection(cs);
                connection.Open();

                SqlCommand command = new SqlCommand("SP_MOM_MeetingVenue_SelectbyID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@MeetingVenueID", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                    model.MeetingVenueName = reader["MeetingVenueName"].ToString();
                }

                reader.Close();
                connection.Close();
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult MeetingVenueAddEdit(MeetingVenue model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);
            sqlConnection.Open();

            SqlCommand command = sqlConnection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;

            if (model.MeetingVenueID == 0)
            {
                command.CommandText = "SP_MOM_MeetingVenue_Insert";
                command.Parameters.Add("@MeetingVenueName", SqlDbType.VarChar).Value = model.MeetingVenueName;
            }
            else
            {
                command.CommandText = "SP_MOM_MeetingVenue_Update";
                command.Parameters.Add("@MeetingVenueID", SqlDbType.Int).Value = model.MeetingVenueID;
                command.Parameters.Add("@MeetingVenueName", SqlDbType.VarChar).Value = model.MeetingVenueName;
            }

            command.ExecuteNonQuery();
            sqlConnection.Close();

            return RedirectToAction("MeetingVenueList");
        }
        #endregion

        #region DeleteMeetingVenue
        [HttpPost]
        public IActionResult DeleteMeetingVenue(int MeetingVenueID)
        {
            try
            {
                string cs = configuration.GetConnectionString("cs");

                SqlConnection sqlConnection = new SqlConnection(cs);
                sqlConnection.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM MOM_Meetings WHERE MeetingVenueID = @ID", sqlConnection);
                checkCmd.Parameters.AddWithValue("@ID", MeetingVenueID);
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                {
                    TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
                    sqlConnection.Close();
                    return RedirectToAction("MeetingVenueList");
                }

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "SP_MOM_MeetingVenue_Delete";
                sqlCommand.Parameters.Add("@MeetingVenueID", SqlDbType.Int).Value = MeetingVenueID;

                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();

                TempData["DeleteSuccess"] = true;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the record.";
            }

            return RedirectToAction("MeetingVenueList");
        }
        #endregion
    }
}