namespace OwlyReaderAPI
{
    public static class WordFilter
    {
        private static readonly HashSet<string> CommonWords = new(StringComparer.OrdinalIgnoreCase)
        {
            // A
            "a", "about", "after", "ain't", "all", "also", "although", "alright", "always", "an", "and", "any", "are", "aren't", "at",
    
            // B
            "be", "been", "being", "both", "bruh", "but", "bye", "bob", "buddy",
    
            // C
            "can", "can't", "came", "come", "comes", "could", "couldn't",
    
            // D
            "did", "didn't", "do", "does", "doesn't", "doing", "don't", "dude",
    
            // E
            "each", "even", "every",
    
            // F
            "few", "for", "from",
    
            // G
            "get", "gets", "getting", "go", "goes", "going", "got", "goodbye",
    
            // H
            "had", "has", "have", "having", "he", "he'd", "he'll", "he's", "her", "here", "herself", "hi", "him", "himself", "his", "how", "huh",
    
            // I
            "i", "i'd", "i'll", "i'm", "i've", "if", "in", "into", "is", "isn't", "it", "it's", "itself",
    
            // J
            "john", "josh", "just",
    
            // L
            "later", "least", "like",
    
            // M
            "make", "makes", "man", "many", "may", "me", "might", "mightn't", "mike", "more", "most", "much", "must", "mustn't", "my", "myself",
    
            // N
            "nah", "never", "no", "nope", "none", "now",
    
            // O
            "of", "off", "often", "ok", "okay", "on", "only", "or", "our", "ourselves", "out", "over",
    
            // P
            "please",
    
            // Q
            "quite",
    
            // R
            "rather", "really",
    
            // S
            "said", "say", "says", "she", "she'd", "she'll", "she's", "should", "shouldn't", "since", "sis", "so", "some", "sorry", "such", "says",
    
            // T
            "tell", "tells", "than", "thank", "thanks", "that", "the", "their", "theirs", "them", "themselves", "then", "there", "these", "they", "they'd", "they'll", "they're", "they've", "this", "those", "through", "to", "today", "told", "too", "took", "tomorrow", "took", "told",
    
            // U
            "uh", "uhh", "uhm", "uh-oh", "um", "umm", "unless", "until", "up", "us",
    
            // V
            "very",
    
            // W
            "was", "wasn't", "we", "we'd", "we'll", "we're", "we've", "were", "weren't", "what", "when", "where", "which", "while", "who", "whom", "why", "will", "won't", "would", "wouldn't",
    
            // Y
            "yeah", "yep", "yes", "yo", "you", "you'd", "you'll", "you're", "you've", "your", "yourself", "yourselves",
    
            // YZ
            "yesterday"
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