using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace OwlyResourceAPI
{
    /// <summary>
    /// Provides methods to read resources from the database using stored procedures.
    /// The class handles both full and limited sets of resources.
    /// </summary>
    public static class ReadResources
    {
        /// <summary>
        /// Retrieves all resources from the database using the "GetResources" stored procedure.
        /// The result is wrapped in a ListOfResources object.
        /// </summary>
        /// <returns>A ListOfResources containing all the resources.</returns>
        public static ListOfResources ReadAll()
        {
            DBConnect dbConnect = new DBConnect();
            MySqlCommand sqlCommand = new MySqlCommand();
            ListOfResources listOfResources = new ListOfResources();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "GetResources"; // Stored procedure for retrieving all resources

            try
            {
                // Execute the query and retrieve the data
                DataTable resourceData = dbConnect.ExecuteQuery(sqlCommand);

                // Iterate over the rows and add each resource to the list
                foreach (DataRow row in resourceData.Rows)
                {
                    listOfResources.AddResource(new Resource(
                        null,
                        (string)row["Name"],  // Resource name
                        (string)row["Link"],  // Resource link
                        (string)row["Description"]  // Resource description
                    ));
                }
                return listOfResources;
            }
            catch (Exception e)
            {
                // Log error and return null if an exception occurs
                Console.WriteLine("Error: ListOfResources-ReadAll: " + e);
                return null;
            }
        }

        /// <summary>
        /// Retrieves a limited set of resources from the database using the "GetLimitedResources" stored procedure.
        /// </summary>
        /// <returns>A ListOfResources containing a limited set of resources.</returns>
        public static ListOfResources ReadLimited()
        {
            DBConnect dbConnect = new DBConnect();
            MySqlCommand sqlCommand = new MySqlCommand();
            ListOfResources listOfResources = new ListOfResources();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "GetLimitedResources"; // Stored procedure for retrieving limited resources

            try
            {
                // Execute the query and retrieve the data
                DataTable resourceData = dbConnect.ExecuteQuery(sqlCommand);

                // Iterate over the rows and add each limited resource to the list
                foreach (DataRow row in resourceData.Rows)
                {
                    listOfResources.AddResource(new Resource(
                        null,
                        (string)row["Name"],  // Resource name
                        (string)row["Link"],  // Resource link
                        null  // No description for limited resources
                    ));
                }
                return listOfResources;
            }
            catch (Exception e)
            {
                // Log error and return null if an exception occurs
                Console.WriteLine("Error: ListOfResources-ReadLimited: " + e);
                return null;
            }
        }
    }
}
