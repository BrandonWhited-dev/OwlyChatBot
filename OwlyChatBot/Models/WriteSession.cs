using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace OwlyChatBot.Models
{
    /// <summary>
    /// Provides functionality to write session data to the database.
    /// </summary>
    public static class WriteSession
    {
        /// <summary>
        /// Creates a new session entry in the database using a stored procedure.
        /// </summary>
        /// <param name="session">The session object containing start and end times.</param>
        /// <returns>
        /// True if the session was successfully written to the database; otherwise, false.
        /// </returns>
        public static bool CreateNew(Session session)
        {
            // Initialize a new database connection handler
            DBConnect dbConnect = new DBConnect();

            // Set up the command to execute the stored procedure
            MySqlCommand sqlCommand = new MySqlCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = "CreateNewSession"
            };

            // Create and configure the @StartTime parameter
            MySqlParameter parameterStartTime = new MySqlParameter("@StartTime", MySqlDbType.DateTime)
            {
                Value = session.StartTime,
                Direction = ParameterDirection.Input
            };

            // Create and configure the @EndTime parameter
            MySqlParameter parameterEndTime = new MySqlParameter("@EndTime", MySqlDbType.DateTime)
            {
                Value = session.EndTime,
                Direction = ParameterDirection.Input
            };

            // Add parameters to the command
            sqlCommand.Parameters.Add(parameterStartTime);
            sqlCommand.Parameters.Add(parameterEndTime);

            // Execute the command and return success status
            if (dbConnect.ExecuteNonQuery(sqlCommand) > -1)
            {
                return true;
            }

            return false;
        }
    }
}
