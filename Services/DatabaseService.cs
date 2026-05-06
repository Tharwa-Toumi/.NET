using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

using Oracle.ManagedDataAccess.Client;using System.Data;namespace TuncoverAdmin.Services
{
    public class DatabaseService
    {

        private static string connectionString = "User Id=system;Password=manager;Data Source=127.0.0.1:1521/xe;";

        public static OracleConnection GetConnection()
        {
            return new OracleConnection(connectionString);
        }
    }
}