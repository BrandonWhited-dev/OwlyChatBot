namespace OwlyReaderAPI
{
    public static class WordFilter
    {
        private static readonly HashSet<string> CommonWords = new(StringComparer.OrdinalIgnoreCase)
        {
            // Articles
            "the", "a", "an",
            
            // Conjunctions
            "and", "or", "but", "if", "so", "because", "although", "unless", "since", "while",
            
            // Prepositions
            "in", "on", "at", "to", "for", "of", "with", "by", "from", "about", "into", "over", "after",
            
            // Pronouns
            "i", "you", "he", "she", "it", "we", "they", "me", "him", "her", "us", "them",
            "my", "your", "his", "her", "its", "our", "their",
            "myself", "yourself", "himself", "herself", "itself", "ourselves", "themselves",
            
            // Auxiliary verbs
            "be", "is", "are", "was", "were", "been", "being",
            "have", "has", "had", "having",
            "do", "does", "did", "doing",
            "can", "could", "will", "would", "shall", "should", "may", "might", "must",
            
            // Common adverbs
            "very", "really", "quite", "rather", "too", "also", "just", "only", "even",
            
            // Numbers and quantifiers
            "one", "two", "three", "many", "much", "some", "any", "all", "both", "each", "every",
            
            // Other common words
            "there", "their", "they're", "here", "where", "when", "what", "who", "which", "why", "how",
            "this", "that", "these", "those", "such", "like", "than", "then", "now", "today", "tomorrow", "yesterday"
        };

        public static bool ShouldFilterWord(string word)
        {
            bool shouldFilter = CommonWords.Contains(word.ToLower());
            if (shouldFilter)
            {
                Console.WriteLine($"Filtered word: {word} (Common word)");
            }
            return shouldFilter;
        }

        public static void PrintCommonWords()
        {
            Console.WriteLine("\n=== Common Words List ===");
            foreach (var word in CommonWords)
            {
                Console.WriteLine(word);
            }
            Console.WriteLine("=== End Common Words List ===\n");
        }
    }
} 