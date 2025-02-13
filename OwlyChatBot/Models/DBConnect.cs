using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;

public class DBConnect
{
    
    private readonly string connectionString;

    public DBConnect()
    {
        var configuration = new ConfigurationManager();
        configuration.SetBasePath(Directory.GetCurrentDirectory()); 
        configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        connectionString = configuration.GetConnectionString("DefaultConnection");
        Console.WriteLine("---"+connectionString);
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
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            
                command.Connection = conn;
                Console.WriteLine("--- Pre-Open Expected: Closed -> " + conn.State);

                try
                {
                    conn.Open();
                    Console.WriteLine("--- Post-Open Expected: Open -> " + conn.State);
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine("❌ MySQL Exception: " + ex.Message);
                    return -1; // Return immediately if connection fails
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ General Exception: " + ex.Message);
                    return -1; // Return immediately if any other error occurs
                }

                // Only execute the command if the connection is open
                if (conn.State == ConnectionState.Open)
                {
                    try
                    {
                        return command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("❌ Query Execution Error: " + ex.Message);
                        return -1;
                    }
                }
            
                return -1; // Fallback return value
                command.Connection = conn;
            Console.WriteLine("---pre open Expeted: Closed ->" + conn.State);
            //conn.Open();
            try
            {
                conn.Open();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("MySQL Exception: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("General Exception: " + ex.Message);
            }
            Console.WriteLine("---post open Expected ->: Open" + conn.State);
            return command.ExecuteNonQuery();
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


