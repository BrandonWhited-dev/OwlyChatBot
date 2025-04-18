using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace OwlyChatBot.Models
{
    /// <summary>
    /// Provides functionality to read session data from the database.
    /// </summary>
    public static class ReadSession
    {
        /// <summary>
        /// Reads all of the durations from the sessions stored in the database
        /// </summary>
        /// <returns>
        /// all a list of durations
        /// </returns>
        public static List<int> GetSessionDurations()
        {
            DBConnect dbConnect = new DBConnect();
            MySqlCommand sqlCommand = new MySqlCommand();
            List<int> durations = new List<int>();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "GetSessionDurations"; // Stored procedure for retrieving all resources

            try
            {
                // Execute the query and retrieve the data
                DataTable sessionData = dbConnect.ExecuteQuery(sqlCommand);

                // Iterate over the rows and add each duration to the list
                foreach (DataRow row in sessionData.Rows)
                {
                    // debug lines
                    var rawVal = row["Duration"];
                    Console.WriteLine("Raw duration from DB: " + rawVal);


                    durations.Add((int)row["Duration"]);
                }

                //debug statements
                Console.WriteLine("Full list of durations:");
                foreach (var d in durations)
                {
                    Console.WriteLine(d + " seconds");
                }

                return durations;
            }
            catch (Exception e)
            {
                // Log error and return null if an exception occurs
                Console.WriteLine("Error: GetSessionDurations: " + e);
                return null;
            }
        }
    }
}

