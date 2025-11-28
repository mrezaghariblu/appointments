using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace InventoryApp
{
    public static class ConnectionManager
    {
        private static readonly string dataDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string databaseFile = Path.Combine(dataDirectory, "Database1.mdf");
        private static readonly string connectionString =
            "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Database1.mdf;Integrated Security=True";
        private static readonly string dbSetupScript = Path.Combine(dataDirectory, "db", "Database.sql");

        static ConnectionManager()
        {
            AppDomain.CurrentDomain.SetData("DataDirectory", dataDirectory);
            EnsureDatabase();
        }

        public static SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection(connectionString);
            return con;
        }

        private static void EnsureDatabase()
        {
            if (File.Exists(databaseFile))
            {
                return;
            }

            CreateDatabaseFile();
            SeedDatabase();
        }

        private static void CreateDatabaseFile()
        {
            string masterConnection = "Data Source=(LocalDB)\\MSSQLLocalDB;Integrated Security=True;Initial Catalog=master";
            string createDbScript = $"CREATE DATABASE [Database1] ON (NAME = N'Database1', FILENAME = '{databaseFile.Replace("'", "''")}')";

            using (SqlConnection connection = new SqlConnection(masterConnection))
            using (SqlCommand command = new SqlCommand(createDbScript, connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void SeedDatabase()
        {
            if (!File.Exists(dbSetupScript))
            {
                return;
            }

            string scriptContent = File.ReadAllText(dbSetupScript);
            IEnumerable<string> batches = SplitSqlBatches(scriptContent);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                foreach (string batch in batches)
                {
                    using (SqlCommand command = new SqlCommand(batch, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private static IEnumerable<string> SplitSqlBatches(string script)
        {
            return Regex
                .Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
                .Where(batch => !string.IsNullOrWhiteSpace(batch))
                .Select(batch => batch.Trim());
        }
    }
}
