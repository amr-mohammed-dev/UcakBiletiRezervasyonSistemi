using System;
using System.Data.SQLite;

namespace WinFormsApp1
{
    public class DatabaseConnection
    {
        private static string connectionString = "Data Source=UcakRezervasyon.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}