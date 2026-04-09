using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class StaffMemberController : Controller
    {
        private readonly IConfiguration configuration;

        public StaffMemberController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        #region StaffMemberList
        [HttpGet]
        public IActionResult StaffMemberList()
        {
            List<MeetingStaff> list = GetStaffMembers(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult StaffMemberList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingStaff> list = GetStaffMembers(searchText);
            return View(list);
        }
        #endregion

        #region GetStaffMembers
        private List<MeetingStaff> GetStaffMembers(string searchText)
        {
            List<MeetingStaff> list = new List<MeetingStaff>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection connect = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = "SP_MOM_Staff_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            if (searchText != null)
                cmd.Parameters.AddWithValue("@SearchText", searchText);
            else
                cmd.Parameters.AddWithValue("@SearchText", DBNull.Value);

            connect.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingStaff model = new MeetingStaff();

                model.StaffID = Convert.ToInt32(reader["StaffID"]);
                model.DepartmentName = reader["DepartmentName"].ToString();
                model.StaffName = reader["StaffName"].ToString();
                model.MobileNo = reader["MobileNo"].ToString();
                model.EmailAddress = reader["EmailAddress"].ToString();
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

        #region StaffMemberAddEdit
        [HttpGet]
        public IActionResult StaffMemberAddEdit(int? id)
        {
            MeetingStaff model = new MeetingStaff();

            ViewBag.DepartmentList = DepartmentDropDown();

            string cs = configuration.GetConnectionString("cs");

            if (id > 0)
            {
                SqlConnection connection = new SqlConnection(cs);
                connection.Open();

                SqlCommand command = new SqlCommand("SP_MOM_Staff_SelectByID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@StaffID", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    model.StaffID = Convert.ToInt32(reader["StaffID"]);
                    model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    model.StaffName = reader["StaffName"].ToString();
                    model.MobileNo = reader["MobileNo"].ToString();
                    model.EmailAddress = reader["EmailAddress"].ToString();
                    model.Remarks = reader["Remarks"].ToString();
                }

                reader.Close();
                connection.Close();
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult StaffMemberAddEdit([FromForm] MeetingStaff model)
        {
            ModelState.Remove("StaffImage");

            if (model.StaffImage != null)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", model.StaffImage.FileName);
                FileStream stream = new(path, FileMode.Create);
                model.StaffImage.CopyTo(stream);
                stream.Close();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DepartmentList = DepartmentDropDown();
                return View(model);
            }

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);
            sqlConnection.Open();

            SqlCommand command = sqlConnection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;

            if (model.StaffID == 0)
            {
                command.CommandText = "SP_MOM_Staff_Insert";
            }
            else
            {
                command.CommandText = "SP_MOM_Staff_Update";
                command.Parameters.Add("@StaffID", SqlDbType.Int).Value = model.StaffID;
            }

            command.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = model.DepartmentID;
            command.Parameters.Add("@StaffName", SqlDbType.NVarChar).Value = model.StaffName;
            command.Parameters.Add("@MobileNo", SqlDbType.NVarChar).Value = model.MobileNo;
            command.Parameters.Add("@EmailAddress", SqlDbType.NVarChar).Value = model.EmailAddress;
            command.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value =
                string.IsNullOrWhiteSpace(model.Remarks) ? "" : model.Remarks;

            command.ExecuteNonQuery();
            sqlConnection.Close();

            return RedirectToAction("StaffMemberList");
        }
        #endregion

        #region DeleteStaffMember
        [HttpPost]
        public IActionResult DeleteStaffMember(int StaffID)
        {
            try
            {
                string cs = configuration.GetConnectionString("cs");

                SqlConnection sqlConnection = new SqlConnection(cs);
                sqlConnection.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM MOM_MeetingMember WHERE StaffID = @ID", sqlConnection);
                checkCmd.Parameters.AddWithValue("@ID", StaffID);
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                {
                    TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
                    sqlConnection.Close();
                    return RedirectToAction("StaffMemberList");
                }

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "SP_MOM_Staff_Delete";
                sqlCommand.Parameters.Add("@StaffID", SqlDbType.Int).Value = StaffID;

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

            return RedirectToAction("StaffMemberList");
        }
        #endregion

        #region DepartmentDropDown
        public List<SelectListItem> DepartmentDropDown()
        {
            List<SelectListItem> deptList = new List<SelectListItem>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);

            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "SP_MOM_Department_DropDown";

            sqlConnection.Open();

            SqlDataReader reader = sqlCommand.ExecuteReader();

            while (reader.Read())
            {
                deptList.Add(new SelectListItem(
                    reader["DepartmentName"].ToString(),
                    reader["DepartmentID"].ToString())
                );
            }

            reader.Close();
            sqlConnection.Close();

            return deptList;
        }
        #endregion
    

    public IActionResult ExportExcel()
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = configuration.GetConnectionString("cs");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "SP_MOM_Staff_SelectAll";
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }

                using (var Workbook = new XLWorkbook())
                {
                    var worksheet = Workbook.Worksheets.Add("StaffMembers");
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;
                        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    }
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            worksheet.Cell(row + 2, col + 1).Value = dt.Rows[row][col]?.ToString();
                        }
                    }
                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        Workbook.SaveAs(stream);
                        var content = stream.ToArray();
                        return File(
                            content,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "StaffMembers.xlsx"
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while exporting to Excel: " + ex.Message;
                return RedirectToAction("StaffMemberList");
            }
        }
    }
}
