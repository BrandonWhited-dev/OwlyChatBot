namespace OwlyReaderAPI
{
    public class WordResponse
    {
        public string OriginalText { get; set; }
        public List<WordDefinition> WordDefinitions { get; set; } = new List<WordDefinition>();

    }
}
