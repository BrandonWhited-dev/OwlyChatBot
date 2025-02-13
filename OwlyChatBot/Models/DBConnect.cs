using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;
namespace OwlyChatBot.Models
{
    public class DBConnect
    {

        private readonly string connectionString;

        public DBConnect()
        {
            var configuration = new ConfigurationManager();
            configuration.SetBasePath(Directory.GetCurrentDirectory());
            configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            connectionString = configuration.GetConnectionString("DefaultConnection");
            Console.WriteLine("DB Connection: " + connectionString);
        }

        public DataTable ExecuteQuery(MySqlCommand command)
        {
            DataTable resultTable = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                command.Connection = conn;
                conn.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    resultTable.Load(reader);
                }
            }
            return resultTable;
        }

        public int ExecuteNonQuery(MySqlCommand command)
        {
            Console.WriteLine("ExecuteNonQuery: ");
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    command.Connection = conn;
                    Console.WriteLine("---pre open Expeted: Closed ==>" + conn.State);
                    conn.Open();
                    Console.WriteLine("---post open Expected: Open ==>" + conn.State);
                    return command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
        }

        public object ExecuteScalar(MySqlCommand command)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                command.Connection = conn;
                conn.Open();
                return command.ExecuteScalar();
            }
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}

