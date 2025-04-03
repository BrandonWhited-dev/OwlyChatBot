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
            dashboardDTO.TopWordsByPOS = GetTopWordsByPOS(posFilter);
            dashboardDTO.POSWordCounts = GetPOSWordCounts();
            dashboardDTO.POSUsageCounts = GetPOSUsageCounts();

            return dashboardDTO;
        }

        
    }
}
