using System.Data;
using MySql.Data.MySqlClient;

namespace OwlyReaderAPI.Services
{
    public class DashboardData
    {
        private readonly DBConnect dbConnect;

        public DashboardData()
        {
            dbConnect = new DBConnect();
        }

        public DashboardDTO GetDashboardData(string posFilter)
        {
            var dashboardDTO = new DashboardDTO();

            dashboardDTO.TopWordsOverall = GetTopWordsOverall();
            dashboardDTO.POSWordCounts = GetPOSWordCounts();
            dashboardDTO.POSUsageCounts = GetPOSUsageCounts();
            dashboardDTO.TopWordsByPOS = GetTopWordsGroupedByPOS();

            return dashboardDTO;
        }

        //This will be the methods utilizing the stored procedures related to the word table in the db. 
        // These will be how we construct a data transfer object to be sent to the monolith for display. 
        private List<WordStat> GetTopWordsOverall()
        {
            var cmd = new MySqlCommand("GetTopWordsOverall")
            {
                CommandType = CommandType.StoredProcedure
            };
            return ParseWordStats(dbConnect.ExecuteQuery(cmd));
        }

        private Dictionary<string, List<WordStat>> GetTopWordsGroupedByPOS()
        {
            var cmd = new MySqlCommand("GetTopWordsGroupedByPOS")
            {
                CommandType = CommandType.StoredProcedure
            };

            var table = dbConnect.ExecuteQuery(cmd);
            var grouped = new Dictionary<string, List<WordStat>>();

            foreach (DataRow row in table.Rows)
            {
                var pos = row["POS"].ToString();
                if (!grouped.ContainsKey(pos))
                {
                    grouped[pos] = new List<WordStat>();
                }

                grouped[pos].Add(new WordStat
                {
                    Word = row["Word"].ToString(),
                    POS = pos, 
                    UsageCount = Convert.ToInt32(row["UsageCount"])
                });
            }

            return grouped;
        }


        private List<WordStat> GetTopWordsByPOS(string pos)
        {
            var cmd = new MySqlCommand("GetTopWordsByPOS")
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@selectedPOS", pos);

            return ParseWordStats(dbConnect.ExecuteQuery(cmd));
        }

        private List<POSUsageStat> GetPOSUsageCounts()
        {
            var cmd = new MySqlCommand("GetUsageCountByPOS")
            {
                CommandType = CommandType.StoredProcedure
            };

            var table = dbConnect.ExecuteQuery(cmd);
            var list = new List<POSUsageStat>();

            foreach (DataRow row in table.Rows)
            {
                list.Add(new POSUsageStat
                {
                    POS = row["POS"].ToString(),
                    UsageCount = Convert.ToInt32(row["UsageCount"])
                });
            }

            return list;
        }

        private List<POSWordCountStat> GetPOSWordCounts()
        {
            var cmd = new MySqlCommand("GetWordCountsByPOS")
            {
                CommandType = CommandType.StoredProcedure
            };

            var table = dbConnect.ExecuteQuery(cmd);
            var list = new List<POSWordCountStat>();

            foreach (DataRow row in table.Rows)
            {
                list.Add(new POSWordCountStat
                {
                    POS = row["POS"].ToString(),
                    Count = Convert.ToInt32(row["UsageCount"])
                });
            }
            return list;
        }

        private List<WordStat> ParseWordStats(DataTable table)
        {
            var list = new List<WordStat>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new WordStat
                {
                    Word = row["Word"].ToString(),
                    POS = row["POS"].ToString(),
                    UsageCount = Convert.ToInt32(row["UsageCount"])
                });
            }
            return list;
        }


    }
}
