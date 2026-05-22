using MySql.Data.MySqlClient;

namespace FujiPootInformationSystem
{
    public class DatabaseConnection
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=pokemon_db;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
