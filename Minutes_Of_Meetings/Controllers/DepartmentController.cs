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

        #region DepartmentList
        public IActionResult DepartmentList()
        {
            List<Department> list = new List<Department>();
            string cs = configuration.GetConnectionString("cs");

            SqlConnection connect = new SqlConnection(cs);
            connect.Open();

            SqlCommand cmd = new SqlCommand("SP_MOM_Department_SelectAll", connect);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Department model = new Department();
                model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                model.DepartmentName = Convert.ToString(reader["DepartmentName"]);
                model.Created = Convert.ToDateTime(reader["Created"]);
                model.Modified = Convert.ToDateTime(reader["Modified"]);

                list.Add(model);
            }

            reader.Close();
            connect.Close();

            return View(list);
            }
        #endregion

        //[HttpGet]
            //public IActionResult DepartmentList()
            //{
            //    List<Department> list = GetDepartments(null);
            //    return View(list);
            //}

            //[HttpPost]
            //public IActionResult DepartmentList(IFormCollection formData)
            //{
            //    string searchText = formData["SearchText"].ToString();

            //    if (string.IsNullOrWhiteSpace(searchText))
            //        searchText = null;

            //    ViewBag.SearchText = searchText;

            //    List<Department> list = GetDepartments(searchText);
            //    return View(list);
            //}

        #region GetDepartments
        private List<Department> GetDepartments(string searchText)
        {
            List<Department> list = new List<Department>();

            string cs = configuration.GetConnectionString("cs");

            SqlConnection connect = new SqlConnection(cs);
            
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = connect;
            cmd.CommandText = "SP_MOM_Department_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            if (searchText != null)
                cmd.Parameters.AddWithValue("@SearchText", searchText);
            else
                cmd.Parameters.AddWithValue("@SearchText", DBNull.Value);

            connect.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Department d = new Department();
                d.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                d.DepartmentName = reader["DepartmentName"].ToString();
                list.Add(d);
            }

            reader.Close();
            connect.Close();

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

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "SP_MOM_Department_Delete";
                sqlCommand.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = DepartmentID;

                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("DepartmentList");
        }
        #endregion
    }
}
