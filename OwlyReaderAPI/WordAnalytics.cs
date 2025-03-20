using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Collections.Concurrent;

namespace OwlyReaderAPI
{
    public class WordAnalytics
    {
        private static readonly DBConnect db = new DBConnect();
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, int>> PartOfSpeechDictionary = new();

        public static void ProcessWordResponse(WordResponse response)
        {
            Console.WriteLine("\n=== Starting Word Response Processing ===");
            Console.WriteLine($"Original Text: {response.OriginalText}");
            Console.WriteLine($"Number of words to process: {response.WordDefinitions.Count}");

            // First, update the in-memory dictionary
            foreach (var wordDef in response.WordDefinitions)
            {
                // Skip if the word should be filtered
                if (WordFilter.ShouldFilterWord(wordDef.Word))
                {
                    Console.WriteLine($"Filtered out common word: {wordDef.Word}");
                    continue;
                }

                Console.WriteLine($"\nProcessing word: {wordDef.Word}");
                Console.WriteLine($"Parts of speech: {string.Join(", ", wordDef.PartsOfSpeech)}");

                foreach (var partOfSpeech in wordDef.PartsOfSpeech)
                {
                    // Update in-memory dictionary
                    var wordDict = PartOfSpeechDictionary.GetOrAdd(partOfSpeech, _ => new ConcurrentDictionary<string, int>());
                    var newCount = wordDict.AddOrUpdate(
                        wordDef.Word.ToLower(),
                        1,
                        (_, count) => count + 1
                    );
                    Console.WriteLine($"Updated in-memory count for '{wordDef.Word}' ({partOfSpeech}): {newCount}");
                    
                    // Update the response with the current count
                    wordDef.UsageCounts[partOfSpeech] = newCount;
                }
            }

            Console.WriteLine("\n=== Updating Database ===");
            // Then, update the database using stored procedure
            foreach (var posEntry in PartOfSpeechDictionary)
            {
                Console.WriteLine($"\nProcessing part of speech: {posEntry.Key}");
                foreach (var wordEntry in posEntry.Value)
                {
                    Console.WriteLine($"Updating database for word: {wordEntry.Key} (Count: {wordEntry.Value})");
                    var sqlCommand = new MySqlCommand()
                    {
                        CommandType = CommandType.StoredProcedure,
                        CommandText = "StoreOrUpdateWord"
                    };
                    sqlCommand.Parameters.AddWithValue("p_Word", wordEntry.Key);
                    sqlCommand.Parameters.AddWithValue("p_POS", posEntry.Key);
                    sqlCommand.Parameters.AddWithValue("p_UsageCount", wordEntry.Value);

                    int result = db.ExecuteNonQuery(sqlCommand);
                    if (result == -1)
                    {
                        Console.WriteLine($"❌ Failed to update database for word: {wordEntry.Key}");
                    }
                    else
                    {
                        Console.WriteLine($"✅ Successfully updated database for word: {wordEntry.Key}");
                    }
                }
            }
            Console.WriteLine("\n=== Word Response Processing Complete ===\n");
        }

        public static Dictionary<string, int> GetWordsByPartOfSpeech(string partOfSpeech)
        {
            Console.WriteLine($"\n=== Retrieving Words for Part of Speech: {partOfSpeech} ===");
            // Get statistics from database instead of in-memory dictionary
            MySqlCommand sqlCommand = new MySqlCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = "GetWordsByType"
            };

            sqlCommand.Parameters.AddWithValue("p_POS", partOfSpeech);

            DataTable wordsData = db.ExecuteQuery(sqlCommand);
            Dictionary<string, int> wordsByType = new();

            Console.WriteLine($"Retrieved {wordsData.Rows.Count} words for {partOfSpeech}");

            foreach (DataRow row in wordsData.Rows)
            {
                string word = (string)row["Word"];
                int count = Convert.ToInt32(row["UsageCount"]);
                wordsByType[word] = count;
                Console.WriteLine($"Word: {word}, Count: {count}");
            }

            Console.WriteLine("=== Word Retrieval Complete ===\n");
            return wordsByType;
        }

        public static void Reset()
        {
            Console.WriteLine("\n=== Resetting Word Analytics ===");
            // Clear both in-memory dictionary and database counts
            PartOfSpeechDictionary.Clear();
            Console.WriteLine("Cleared in-memory dictionary");
            
            // might want to add a ResetWordCounts stored procedure to database
            // For now just clear the in-memory dictionary
            Console.WriteLine("=== Reset Complete ===\n");
        }
    }
}
