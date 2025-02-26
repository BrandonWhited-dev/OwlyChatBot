using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace OwlyResourceAPI
{
    public static class ReadResources
    {
        public static ListOfResources ReadAll()
        {
            DBConnect dbConnect = new DBConnect();
            MySqlCommand sqlCommand = new MySqlCommand();
            ListOfResources listOfResources = new ListOfResources();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "GetResources";
            DataTable resourceData = dbConnect.ExecuteQuery(sqlCommand);

            foreach (DataRow row in resourceData.Rows)
            {
                listOfResources.AddResource(new Resource(
                       null,
                       (string)row["Name"],
                       (string)row["Link"],
                       (string)row["Description"]
                      ));
            }

            return listOfResources;
        }

        public static ListOfResources ReadLimited()
        {
            DBConnect dbConnect = new DBConnect();
            MySqlCommand sqlCommand = new MySqlCommand();
            ListOfResources listOfResources = new ListOfResources();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.CommandText = "GetLimitedResources";
            DataTable resourceData = dbConnect.ExecuteQuery(sqlCommand);

            foreach (DataRow row in resourceData.Rows)
            {
                listOfResources.AddResource(new Resource(
                       null,
                       (string)row["Name"],
                       (string)row["Link"],
                       null
                      ));
            }

            return listOfResources;
        }
    }
}
