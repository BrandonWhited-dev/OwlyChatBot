using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.IO;

public class DBConnect
{
    
    private readonly string connectionString;

    public DBConnect(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("DefaultConnection");
    }
   
    public DataTable ExecuteQuery(SqlCommand command)
    {
        DataTable resultTable = new DataTable();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            command.Connection = conn;
            conn.Open();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                resultTable.Load(reader);
            }
        }
        return resultTable;
    }

    public int ExecuteNonQuery(SqlCommand command)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            command.Connection = conn;
            conn.Open();
            return command.ExecuteNonQuery();
        }
    }

    public object ExecuteScalar(SqlCommand command)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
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


