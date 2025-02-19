using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace OwlyChatBot.Models
{
    public static class WriteSession
    {
        public static bool CreateNew(Session session)
        {
            DBConnect dbConnect = new DBConnect();
            MySqlCommand sqlCommand = new MySqlCommand();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "CreateNewSession";

            MySqlParameter parameterStartTime = new MySqlParameter("@StartTime", MySqlDbType.DateTime);
            parameterStartTime.Value = session.StartTime;
            parameterStartTime.Direction = ParameterDirection.Input;

            MySqlParameter parameterEndTime = new MySqlParameter("@EndTime", MySqlDbType.DateTime);
            parameterEndTime.Value = session.EndTime;
            parameterEndTime.Direction = ParameterDirection.Input;
            sqlCommand.Parameters.Add(parameterStartTime);
            sqlCommand.Parameters.Add(parameterEndTime);
            if (dbConnect.ExecuteNonQuery(sqlCommand) > -1)
            {
                return true;
            }
            return false;
        }
       
    }
}
