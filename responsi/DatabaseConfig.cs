using Npgsql;

namespace responsi
{
    public static class DatabaseConfig
    {
        private static string _host = "localhost";
        private static string _port = "5433";
        private static string _username = "postgres";
        private static string _password = "postgres";
        private static string _database = "responsi";

        public static string ConnectionString
        {
            get
            {
                return $"Host={_host};Port={_port};Username={_username};Password={_password};Database={_database};Include Error Detail=true";
            }
        }

        public static void Configure(string host, string port, string username, string password, string database)
        {
            _host = host;
            _port = port;
            _username = username;
            _password = password;
            _database = database;
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var conn = new NpgsqlConnection(ConnectionString))
                {
                    conn.Open();
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
