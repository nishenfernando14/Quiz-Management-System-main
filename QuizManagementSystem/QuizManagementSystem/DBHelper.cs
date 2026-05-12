using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuizManagementSystem
{
    public static class DBHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["QuizDB"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}
