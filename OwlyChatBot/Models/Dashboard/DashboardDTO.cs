using Google.Protobuf;

namespace OwlyChatBot.Models.Dashboard
{
    public class DashboardDTO
    {
        public List<WordStat> TopWordsOverall { get; set; } = new();
        public Dictionary<string, List<WordStat>> TopWordsByPOS { get; set; } = new();
        public List<POSUsageStat> POSUsageCounts { get; set; } = new();
        public List<POSWordCountStat> POSWordCounts { get; set; } = new();

        public string AverageSessionDuration { get; set; }

    }

    public class WordStat
    {
        public string Word { get; set; }
        public string POS { get; set; }
        public int UsageCount { get; set; }
    }

    public class POSUsageStat
    {
        public string POS { get; set; }
        public int UsageCount { get; set; }
    }

    public class POSWordCountStat
    {
        public string POS { get; set; }
        public int UsageCount { get; set; }
    }
}
