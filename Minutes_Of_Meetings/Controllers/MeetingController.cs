using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingController : Controller
    {
        private readonly IConfiguration _configuration;
        private object configuration;

        public MeetingController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #region MeetingList
        [HttpGet]
        public IActionResult MeetingList()
        {
            List<Meetings> list = GetMeetings(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingList(IFormCollection form)
        {
            string searchText = form["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<Meetings> list = GetMeetings(searchText);

            return View(list);
        }
        #endregion

        #region GetMeetings
        private List<Meetings> GetMeetings(string searchText)
        {
            List<Meetings> list = new List<Meetings>();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));

            using SqlCommand cmd = new SqlCommand("SP_MOM_Meetings_SelectAll", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SearchText",
                string.IsNullOrEmpty(searchText) ? DBNull.Value : searchText);

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Meetings model = new Meetings();

                model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                model.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                model.MeetingVenueName = reader["MeetingVenueName"].ToString();
                model.MeetingTypeName = reader["MeetingTypeName"].ToString();
                model.DepartmentName = reader["DepartmentName"].ToString();
                model.MeetingDescription = reader["MeetingDescription"].ToString();
                model.DocumentPath = reader["DocumentPath"].ToString();
                model.Created = Convert.ToDateTime(reader["Created"]);
                model.Modified = Convert.ToDateTime(reader["Modified"]);
                model.isCancelled = Convert.ToBoolean(reader["IsCancelled"]);

                if (reader["CancellationDateTime"] != DBNull.Value)
                    model.CancellationDateTime = Convert.ToDateTime(reader["CancellationDateTime"]);

                model.CancellationReason = reader["CancellationReason"].ToString();

                list.Add(model);
            }

            return list;
        }
        #endregion

        #region MeetingAddEdit
        [HttpGet]
        public IActionResult MeetingAddEdit(int? id)
        {
            Meetings model = new Meetings();

            ViewBag.VenueList = VenueDropDown();
            ViewBag.TypeList = TypeDropDown();
            ViewBag.DepartmentList = DepartmentDropDown();

            if (id > 0)
            {
                using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));

                using SqlCommand cmd = new SqlCommand("SP_MOM_Meetings_SelectByID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingID", id);

                con.Open();

                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                    model.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                    model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                    model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                    model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    model.MeetingDescription = reader["MeetingDescription"].ToString();
                    model.DocumentPath = reader["DocumentPath"].ToString();
                    model.isCancelled = Convert.ToBoolean(reader["IsCancelled"]);
                    model.CancellationReason = reader["CancellationReason"].ToString();

                    if (reader["CancellationDateTime"] != DBNull.Value)
                        model.CancellationDateTime = Convert.ToDateTime(reader["CancellationDateTime"]);
                }
            }

            return View(model);
        }
        #endregion

        #region MeetingSave
        [HttpPost]
        public IActionResult MeetingSave(Meetings model)
        {
            ModelState.Remove("MeetingVenueName");
            ModelState.Remove("MeetingTypeName");
            ModelState.Remove("DepartmentName");
            ModelState.Remove("MeetingDate");
            ModelState.Remove("Created");
            ModelState.Remove("Modified");
            ModelState.Remove("CancellationDateTime");
            ModelState.Remove("CancellationReason");
            ModelState.Remove("MeetingDescription");
            ModelState.Remove("DocumentPath");
            ModelState.Remove("DocumentFile");
            ModelState.Remove("File");

            if (!ModelState.IsValid)
            {
                ViewBag.VenueList = VenueDropDown();
                ViewBag.TypeList = TypeDropDown();
                ViewBag.DepartmentList = DepartmentDropDown();

                return View("MeetingAddEdit", model);
            }

            if (model.File != null)
            {
                string fileName = Path.GetFileName(model.File.FileName);
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.File.CopyTo(stream);
                }

                model.DocumentPath = fileName;
            }

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));
            con.Open();

            using SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;

            if (model.MeetingID == 0)
            {
                cmd.CommandText = "SP_MOM_Meetings_Insert";
            }
            else
            {
                cmd.CommandText = "SP_MOM_Meetings_Update";
                cmd.Parameters.Add("@MeetingID", SqlDbType.Int).Value = model.MeetingID;
            }
            cmd.Parameters.Add("@MeetingDate", SqlDbType.DateTime).Value = model.MeetingDate;
            cmd.Parameters.Add("@MeetingVenueID", SqlDbType.Int).Value = model.MeetingVenueID;
            cmd.Parameters.Add("@MeetingTypeID", SqlDbType.Int).Value = model.MeetingTypeID;
            cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = model.DepartmentID;
            cmd.Parameters.Add("@MeetingDescription", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(model.MeetingDescription) ? DBNull.Value : model.MeetingDescription;
            cmd.Parameters.Add("@DocumentPath", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(model.DocumentPath) ? DBNull.Value : model.DocumentPath;
            cmd.Parameters.Add("@IsCancelled", SqlDbType.Bit).Value = model.isCancelled;
            cmd.Parameters.Add("@CancellationReason", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(model.CancellationReason) ? DBNull.Value : model.CancellationReason;

            cmd.ExecuteNonQuery();

            return RedirectToAction("MeetingList");
        }
        #endregion

        #region DeleteMeeting
        [HttpPost]
        public IActionResult DeleteMeeting(int MeetingID)
        {
            try
            {
                using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));
                con.Open();

                using SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM MOM_MeetingMember WHERE MeetingID = @ID", con);
                checkCmd.Parameters.AddWithValue("@ID", MeetingID);
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                {
                    TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
                    con.Close();
                    return RedirectToAction("MeetingList");
                }

                using SqlCommand cmd = new SqlCommand("SP_MOM_Meetings_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingID", MeetingID);

                cmd.ExecuteNonQuery();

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

            return RedirectToAction("MeetingList");
        }
        #endregion

        #region VenueDropDown
        public List<SelectListItem> VenueDropDown()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));

            using SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_DropDown", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SelectListItem(reader["MeetingVenueName"].ToString(),
                    reader["MeetingVenueID"].ToString()));
            }

            return list;
        }
        #endregion

        #region TypeDropDown
        public List<SelectListItem> TypeDropDown()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));

            using SqlCommand cmd = new SqlCommand("PR_MOM_MeetingTypeDropDown", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SelectListItem(reader["MeetingTypeName"].ToString(),
                    reader["MeetingTypeID"].ToString()));
            }

            return list;
        }
        #endregion

        #region DepartmentDropDown
        public List<SelectListItem> DepartmentDropDown()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("cs"));

            using SqlCommand cmd = new SqlCommand("SP_MOM_Department_DropDown", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new SelectListItem(reader["DepartmentName"].ToString(),
                    reader["DepartmentID"].ToString()));
            }

            return list;
        }
        #endregion
    public IActionResult ExportExcel()
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = _configuration.GetConnectionString("cs");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "SP_MOM_Meetings_SelectAll";
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }

                using (var Workbook = new XLWorkbook())
                {
                    var worksheet = Workbook.Worksheets.Add("Meeting");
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
                            "Meeting.xlsx"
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