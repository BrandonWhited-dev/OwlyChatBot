namespace OwlyReaderAPI
{
    public class DashbaordDTO
    {

        public List<WordStat> TopWordsOverall { get; set; } = new();
        public List<WordStat> TopWordsByPOS { get; set; } = new();

        public List<POSUsageStat> POSUSageCounts { get; set; } = new();

        public List<POSWordCountStat> POSWordCounts { get; set; } = new();

    }

    public class WordStat
    {
        public string Word { get; set; }
        public string POS { get; set; }
        public int UsageCount { get; set; }

    }

    public class  POSUsageStat
    {
        public string POS { get; set; }
        public int UsageCount { get; set; }

    }

    public class POSWordCountStat
    {
        public string POS { get; set; }
        public int Count { get; set; }

    }
}
