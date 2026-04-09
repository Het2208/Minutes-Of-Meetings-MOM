using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingTypeController : Controller
    {
        private readonly IConfiguration configuration;

        public MeetingTypeController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        #region MeetingTypeList
        [HttpGet]
        public IActionResult MeetingTypeList()
        {
            List<MeetingType> list = GetMeetingTypes(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingTypeList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingType> list = GetMeetingTypes(searchText);
            return View(list);
        }
        #endregion

        #region GetMeetingTypes
        private List<MeetingType> GetMeetingTypes(string searchText)
        {
            List<MeetingType> list = new List<MeetingType>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection connect = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = "SP_MOM_MeetingType_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            if (searchText != null)
                cmd.Parameters.AddWithValue("@SearchText", searchText);
            else
                cmd.Parameters.AddWithValue("@SearchText", DBNull.Value);

            connect.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingType m = new MeetingType();
                m.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                m.MeetingTypeName = reader["MeetingTypeName"].ToString();
                m.Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString();
                m.Created = Convert.ToDateTime(reader["Created"]);
                m.Modified = Convert.ToDateTime(reader["Modified"]);
                list.Add(m);
            }

            reader.Close();
            connect.Close();

            return list;
        }
        #endregion

        #region MeetingTypeAddEdit
        [HttpGet]
        public IActionResult MeetingTypeAddEdit(int? id)
        {
            MeetingType model = new MeetingType();
            string cs = configuration.GetConnectionString("cs");

            if (id > 0)
            {
                SqlConnection connection = new SqlConnection(cs);
                connection.Open();

                SqlCommand command = new SqlCommand("SP_MOM_MeetingType_SelectbyID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@MeetingTypeID", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                    model.MeetingTypeName = reader["MeetingTypeName"].ToString();
                    model.Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString();
                }

                reader.Close();
                connection.Close();
            }

            return View(model);
        }
        [HttpPost]
        public IActionResult MeetingTypeAddEdit(MeetingType model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);
            sqlConnection.Open();

            SqlCommand command = sqlConnection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;

            if (model.MeetingTypeID == 0)
            {
                command.CommandText = "SP_MOM_MeetingType_Insert";
                command.Parameters.Add("@MeetingTypeName", SqlDbType.NVarChar).Value = model.MeetingTypeName;
                command.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value =
                    string.IsNullOrWhiteSpace(model.Remarks) ? "" : model.Remarks;
            }
            else
            {
                command.CommandText = "SP_MOM_MeetingType_Update";
                command.Parameters.Add("@MeetingTypeID", SqlDbType.Int).Value = model.MeetingTypeID;
                command.Parameters.Add("@MeetingTypeName", SqlDbType.NVarChar).Value = model.MeetingTypeName;
                command.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value =
                    string.IsNullOrWhiteSpace(model.Remarks) ? "" : model.Remarks;
            }

            command.ExecuteNonQuery();
            sqlConnection.Close();

            return RedirectToAction("MeetingTypeList");
        }
        #endregion

        #region DeleteMeetingType
        [HttpPost]
        public IActionResult DeleteMeetingType(int MeetingTypeID)
        {
            try
            {
                string cs = configuration.GetConnectionString("cs");

                SqlConnection sqlConnection = new SqlConnection(cs);
                sqlConnection.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM MOM_Meetings WHERE MeetingTypeID = @MeetingTypeID", sqlConnection);
                checkCmd.Parameters.AddWithValue("@MeetingTypeID", MeetingTypeID);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
                    sqlConnection.Close();
                    return RedirectToAction("MeetingTypeList");
                }

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "SP_MOM_MeetingType_Delete";
                sqlCommand.Parameters.Add("@MeetingTypeID", SqlDbType.Int).Value = MeetingTypeID;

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

            return RedirectToAction("MeetingTypeList");
        }
        #endregion
    }
}