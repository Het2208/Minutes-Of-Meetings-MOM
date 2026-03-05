using Microsoft.Data.SqlClient;
using System.Data;

namespace Minutes_Of_Meetings.Data
{
    public class DBHelper
    {
        private readonly IConfiguration configuration;

        public DBHelper(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        // ✅ Get Open Connection
        private SqlConnection GetConnection()
        {
            string cs = configuration.GetConnectionString("cs");
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            return con;
        }

        // ✅ Execute Non Query (Insert / Update / Delete)
        public void ExecuteNonQuery(string spName, params SqlParameter[] parameters)
        {
            SqlConnection con = GetConnection();

            SqlCommand cmd = new SqlCommand(spName, con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // ✅ Execute Reader (Select)
        public SqlDataReader ExecuteReader(string spName, params SqlParameter[] parameters)
        {
            SqlConnection con = GetConnection();

            SqlCommand cmd = new SqlCommand(spName, con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }

        // ✅ Execute Scalar (Single value like Count)
        public object ExecuteScalar(string spName, params SqlParameter[] parameters)
        {
            SqlConnection con = GetConnection();

            SqlCommand cmd = new SqlCommand(spName, con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            object result = cmd.ExecuteScalar();
            con.Close();

            return result;
        }
    }
}
