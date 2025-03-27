using System;
namespace OwlyChatBot.Models
{
    //Create a new connecting to testing table, as users table is in here. The return should return just 'Parker', '25' as thats all that is in there rn for testing.
    public class Users
    {
        //public void AddUser(string name, int age)
        //{
        //    using (var db = new DBConnect())
        //    {
        //        using (var conn = db.GetConnection())
        //        {
        //            using (var cmd = new MySqlCommand("AddUser", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@UserName", name);
        //                cmd.Parameters.AddWithValue("@UserAge", age);

        //                conn.Open();
        //                cmd.ExecuteNonQuery();
        //            }
        //        }
        //    }
        //}
        //public DataTable GetAllUsers()
        //{
        //    using (var db = new DBConnect())
        //    {
        //        using (var cmd = new MySqlCommand("GetAllUsers"))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            return db.ExecuteQuery(cmd);
        //        }
        //    }
        //}

    }
}