using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingMemberController : Controller
    {
        private readonly IConfiguration configuration;

        public MeetingMemberController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        #region MeetingMemberList
        [HttpGet]
        public IActionResult MeetingMemberList()
        {
            List<MeetingMember> list = GetMeetingMembers(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingMemberList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingMember> list = GetMeetingMembers(searchText);
            return View(list);
        }
        #endregion

        #region GetMeetingMembers
        private List<MeetingMember> GetMeetingMembers(string searchText)
        {
            List<MeetingMember> list = new List<MeetingMember>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection connect = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = "SP_MOM_MeetingMember_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            if (searchText != null)
                cmd.Parameters.AddWithValue("@SearchText", searchText);
            else
                cmd.Parameters.AddWithValue("@SearchText", DBNull.Value);

            connect.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingMember model = new MeetingMember();

                model.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                model.MeetingTypeName = reader["MeetingTypeName"].ToString();
                model.StaffName = reader["StaffName"].ToString();
                model.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                model.Remarks = reader["Remarks"].ToString();
                model.Created = Convert.ToDateTime(reader["Created"]);
                model.Modified = Convert.ToDateTime(reader["Modified"]);

                list.Add(model);
            }

            reader.Close();
            connect.Close();

            return list;
        }
        #endregion

        #region MeetingMemberAddEdit
        [HttpGet]
        public IActionResult MeetingMemberAddEdit(int? id)
        {
            MeetingMember model = new MeetingMember();

            ViewBag.MeetingList = MeetingDropDown();
            ViewBag.StaffList = StaffDropDown();

            string cs = configuration.GetConnectionString("cs");

            if (id > 0)
            {
                SqlConnection connection = new SqlConnection(cs);
                connection.Open();

                SqlCommand command = new SqlCommand("SP_MOM_MeetingMember_SelectByID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@MeetingMemberID", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                    model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                    model.StaffID = Convert.ToInt32(reader["StaffID"]);
                    model.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                    model.Remarks = reader["Remarks"].ToString();
                }

                reader.Close();
                connection.Close();
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult MeetingMemberAddEdit(MeetingMember model)
        {
            if (model.MeetingID == 0 || model.StaffID == 0)
            {
                ViewBag.MeetingList = MeetingDropDown();
                ViewBag.StaffList = StaffDropDown();
                ModelState.AddModelError("", "Please select Meeting and Staff");
                return View(model);
            }

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);
            sqlConnection.Open();

            SqlCommand command = sqlConnection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;

            if (model.MeetingMemberID == 0)
            {
                command.CommandText = "SP_MOM_MeetingMember_Insert";
            }
            else
            {
                command.CommandText = "SP_MOM_MeetingMember_Update";
                command.Parameters.Add("@MeetingMemberID", SqlDbType.Int).Value = model.MeetingMemberID;
            }

            command.Parameters.Add("@MeetingID", SqlDbType.Int).Value = model.MeetingID;
            command.Parameters.Add("@StaffID", SqlDbType.Int).Value = model.StaffID;
            command.Parameters.Add("@IsPresent", SqlDbType.Bit).Value = model.IsPresent;
            command.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(model.Remarks) ? "" : model.Remarks;

            command.ExecuteNonQuery();
            sqlConnection.Close();

            return RedirectToAction("MeetingMemberList");
        }
        #endregion

        #region DeleteMember
        [HttpPost]
        public IActionResult DeleteMember(int MeetingMemberID)
        {
            try
            {
                string cs = configuration.GetConnectionString("cs");

                SqlConnection sqlConnection = new SqlConnection(cs);
                sqlConnection.Open();

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "SP_MOM_MeetingMember_Delete";
                sqlCommand.Parameters.Add("@MeetingMemberID", SqlDbType.Int).Value = MeetingMemberID;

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

            return RedirectToAction("MeetingMemberList");
        }
        #endregion

        #region MeetingDropDown
        #region MeetingDropDown
        public List<SelectListItem> MeetingDropDown()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PR_Meeting_Dropdown";

            sqlConnection.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SelectListItem(
                    reader["DisplayText"].ToString(),   
                    reader["MeetingID"].ToString()      
                ));
            }

            reader.Close();
            sqlConnection.Close();

            return list;
        }
        #endregion
        #endregion

        #region StaffDropDown
        public List<SelectListItem> StaffDropDown()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_MOM_Staff_DropDown";

            sqlConnection.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SelectListItem(
                    reader["StaffName"].ToString(),
                    reader["StaffID"].ToString()));
            }

            reader.Close();
            sqlConnection.Close();

            return list;
        }
        #endregion
    }
}