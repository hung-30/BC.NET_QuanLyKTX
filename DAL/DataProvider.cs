using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyKTX.DAL
{
    public class DataProvider
    {
        private static DataProvider _instance;
        public static DataProvider Instance => _instance ??= new DataProvider();

        private readonly string _connectionString;

        private DataProvider()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["KTX"]?.ConnectionString
                ?? @"Server=.\SQLEXPRESS;Database=KyTucXa_DB;Integrated Security=True;TrustServerCertificate=True;";
        }

        public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

        public object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteScalar();
        }
    }
}
