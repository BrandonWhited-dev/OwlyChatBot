using Microsoft.Data.SqlClient;
using System.Data;

namespace OwlyChatBot.Models
{
    public static class WriteSession
    {
        public static bool CreateNew(Session session)
        {
            DBConnect dbConnect = new DBConnect();
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "P4_CreateNewContingency";

            SqlParameter parameterStartTime = new SqlParameter("@StartTime", SqlDbType.DateTime);
            parameterStartTime.Value = session.StartTime;
            parameterStartTime.Direction = ParameterDirection.Input;

            SqlParameter parameterEndTime = new SqlParameter("@EndTime", SqlDbType.DateTime);
            parameterEndTime.Value = session.EndTime;
            parameterEndTime.Direction = ParameterDirection.Input;

            if (dbConnect.ExecuteNonQuery(sqlCommand) > -1)
            {
                return true;
            }
            return false;
        }
    }
}
