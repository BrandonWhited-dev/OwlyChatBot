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
                    Console.WriteLine("---pre open Expected: Closed ==> " + conn.State);

                    conn.Open();  // <=== CRASHES HERE

                    Console.WriteLine("---post open Expected: Open ==> " + conn.State);
                    return command.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex)  // Catch MySQL errors
            {
                Console.WriteLine($"❌ MySQL Error: {ex.Message} (Code: {ex.Number})");
                Console.WriteLine($"📌 Stack Trace: {ex.StackTrace}");
                return -1;
            }
            catch (Exception ex)  // Catch general errors
            {
                Console.WriteLine($"❌ General Error: {ex.Message}");
                Console.WriteLine($"📌 Stack Trace: {ex.StackTrace}");
                return -1;
            }
            finally
            {
                Console.WriteLine("🔄 Finally block reached.");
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

