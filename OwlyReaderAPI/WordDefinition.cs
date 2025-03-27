namespace OwlyReaderAPI
{
    public class WordDefinition
    {
        public string Word { get; set; }

        public List<string> PartsOfSpeech { get; set; } = new List<string>();

        public Dictionary<string, int> UsageCounts { get; set; } = new Dictionary<string, int>();

    }
}
