using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IConfiguration configuration;
        public DepartmentController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        #region Department List

        [HttpGet]
        public IActionResult DepartmentList()
        {
            List<Department> list = GetDepartments(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult DepartmentList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<Department> list = GetDepartments(searchText);
            return View(list);
        }
        private List<Department> GetDepartments(string searchText)
        {
            List<Department> list = new List<Department>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection connection = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connection;
            cmd.CommandText = "SP_MOM_Department_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            if (searchText != null)
                cmd.Parameters.AddWithValue("@SearchText", searchText);
            else
                cmd.Parameters.AddWithValue("@SearchText", DBNull.Value);

            connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Department d = new Department();
                d.DepartmentID = Convert.ToInt32(reader["DepartmentId"]);
                d.DepartmentName = reader["DepartmentName"].ToString();
                d.Created = Convert.ToDateTime(reader["Created"]);
                d.Modified = Convert.ToDateTime(reader["Modified"]);
                list.Add(d);
            }

            reader.Close();
            connection.Close();

            return list;
        }
        #endregion

        #region DepartmentAddEdit
        [HttpGet]
        public IActionResult DepartmentAddEdit(int? id)
        {
            Department model = new Department();
            string cs = configuration.GetConnectionString("cs");

            if (id > 0)
            {
                SqlConnection connection = new SqlConnection(cs);
                connection.Open();

                SqlCommand command = new SqlCommand("SP_MOM_Department_SelectbyID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@DepartmentID", id);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    model.DepartmentName = reader["DepartmentName"].ToString();
                }

                reader.Close();
                connection.Close();
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult DepartmentAddEdit(Department model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string cs = configuration.GetConnectionString("cs");

            SqlConnection sqlConnection = new SqlConnection(cs);
            sqlConnection.Open();

            SqlCommand command = sqlConnection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;

            if (model.DepartmentID == 0)
            {
                command.CommandText = "SP_MOM_Department_Insert";
                command.Parameters.Add("@DepartmentName", SqlDbType.VarChar).Value = model.DepartmentName;
            }
            else
            {
                command.CommandText = "SP_MOM_Department_Update";
                command.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = model.DepartmentID;
                command.Parameters.Add("@DepartmentName", SqlDbType.VarChar).Value = model.DepartmentName;
            }

            command.ExecuteNonQuery();
            sqlConnection.Close();

            return RedirectToAction("DepartmentList");
        }
        #endregion

        #region DeleteDepartment
        [HttpPost]
        public IActionResult DeleteDepartment(int DepartmentID)
        {
            try
            {
                string cs = configuration.GetConnectionString("cs");

                SqlConnection sqlConnection = new SqlConnection(cs);
                sqlConnection.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT (SELECT COUNT(1) FROM MOM_Meetings WHERE DepartmentID = @ID) + (SELECT COUNT(1) FROM MOM_Staff WHERE DepartmentID = @ID)", sqlConnection);
                checkCmd.Parameters.AddWithValue("@ID", DepartmentID);
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                {
                    TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
                    sqlConnection.Close();
                    return RedirectToAction("DepartmentList");
                }

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "SP_MOM_Department_Delete";
                sqlCommand.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = DepartmentID;

                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();

                TempData["DeleteSuccess"] = true;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                TempData["ErrorMessage"] = "Cannot delete this record. It is used in another table.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the record.";
            }

            return RedirectToAction("DepartmentList");
        }
        #endregion
    }
}
