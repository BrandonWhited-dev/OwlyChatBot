using MySql.Data.MySqlClient;
using System;
using System.Data;

public class DBConnect
{
    private readonly string connectionString;

    public DBConnect()
    {
        connectionString = "Server=ls-ed58e94d6e37191d960e2966bcc25002845b5f3e.cv2myg8wismj.us-east-1.rds.amazonaws.com;" +
                          "Database=OwlyDatabase;User=Owlyadmin;Password=TempleOwls25!;Port=3306;SslMode=None;";
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }

    public DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
    {
        using (MySqlConnection conn = GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
    }

    public int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
    {
        using (MySqlConnection conn = GetConnection())
        {
            conn.Open();
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }
    }
}

