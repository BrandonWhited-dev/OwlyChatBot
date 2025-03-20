using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using OwlyReaderAPI;
using System.Reflection.Metadata.Ecma335;

namespace OwlyReaderAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DictionaryAPIController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.dictionaryapi.dev/api/v2/entries/en/";

        public DictionaryAPIController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        // Text analyzer
        // This will be the process by which we analyze a given JSON response, and target the content of said JSON object.
        [HttpPost("analyze-json")]

        // Using the new helper method, extract the user content from the JSON payload
        public async Task<IActionResult> AnalyzeJson([FromBody] JsonElement jsonPayload)
        {
            string inputText = ChatLogProcessor.ExtractUserMessages(jsonPayload.GetRawText());

            if (string.IsNullOrEmpty(inputText))
            {
                return BadRequest("No valid user messages found in JSON");
            }
            Console.WriteLine("input on AnalyzeJson: " + inputText);

            return await AnalyzeText(inputText);

        }

        // Take a look at the new concatinated string returned from the helper method and send it to the API

        [HttpGet(Name = "analyze")]
        public async Task<IActionResult> AnalyzeText(string inputText)
        {
            Console.WriteLine("\n=== Starting Text Analysis ===");
            Console.WriteLine($"Input Text: {inputText}");

            var response = new WordResponse { OriginalText = inputText };
            var words = inputText.Split(new[] { ' ', ',', '.', '?', '!', '/' }, StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"Split into {words.Length} words");

            foreach (var word in words)
            {
                Console.WriteLine($"\nProcessing word: {word}");
                var apiResult = await GetWordInfoAsync(word.ToLower());
                var wordDef = new WordDefinition { Word = word };

                if (apiResult?.Meanings != null)
                {
                    var uniquePartsOfSpeech = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var meaning in apiResult.Meanings)
                    {
                        Console.WriteLine($"Found Part of Speech: {meaning.PartOfSpeech} for {word}");
                        if (IsRelevantPartOfSpeech(meaning.PartOfSpeech))
                        {
                            uniquePartsOfSpeech.Add(meaning.PartOfSpeech);
                        }
                    }
                    wordDef.PartsOfSpeech.AddRange(uniquePartsOfSpeech);
                    Console.WriteLine($"Final parts of speech for {word}: {string.Join(", ", uniquePartsOfSpeech)}");
                }
                else
                {
                    Console.WriteLine($"No meanings found for word: {word}");
                }
                response.WordDefinitions.Add(wordDef);
            }

            // Process the response with WordAnalytics
            Console.WriteLine("\n=== Starting Word Analytics Processing ===");
            WordAnalytics.ProcessWordResponse(response);

            // Return both the original response and the processed statistics
            var result = new
            {
                WordAnalysis = response,
                Statistics = WordAnalytics.GetWordStatistics()
            };

            Console.WriteLine("=== Text Analysis Complete ===\n");
            return Ok(result);
        }

        // Physically grab the word and send it to the API, wait for its response,
        // and allow for the other methods to utilize the definition returned

        private async Task<DictionaryAPIResponse?> GetWordInfoAsync(string word)
        {
            try
            {
                Console.WriteLine($"Fetching API data for word: {word}");
                var response = await _httpClient.GetAsync($"{BaseUrl}{word}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API response for '{word}': {jsonResponse}");
                    return JsonSerializer.Deserialize<List<DictionaryAPIResponse>>(jsonResponse)?.FirstOrDefault();
                }
                else
                {
                    Console.WriteLine($"API request failed for '{word}': {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error contacting Dictionary API for '{word}': {ex.Message}");
            }
            return null;
        }

        // Identify parts of speech based on the criteria we are looking for. Ignore "the" "a", etc. 
        // This flag should help us narrow down what words we store for later.
        private bool IsRelevantPartOfSpeech(string partOfSpeech)
        {
            var relevantParts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "verb", "adjective", "noun", "adverb" };
            return relevantParts.Contains(partOfSpeech);
        }

        // Constructor for API response
        public class DictionaryAPIResponse
        {
            [JsonPropertyName("Word")]
            public string Word { get; set; }
            [JsonPropertyName("meanings")]
            public List<Meaning> Meanings { get; set; } = new();
        }
        // constructor for meaning 
        public class Meaning
        {
            [JsonPropertyName("partOfSpeech")]
            public string PartOfSpeech { get; set; }

            [JsonPropertyName("definitions")]
            public List<Definition> Definitions { get; set; } = new();
        }

        public class Definition
        {
            [JsonPropertyName("definition")]
            public string DefinitionText { get; set; }

            [JsonPropertyName("example")]
            public string Example { get; set; }

        }

        [HttpGet("statistics")]
        public IActionResult GetAllStatistics()
        {
            Console.WriteLine("\n=== Retrieving All Statistics ===");
            var stats = WordAnalytics.GetWordStatistics();
            Console.WriteLine($"Retrieved statistics for {stats.Count} parts of speech");
            return Ok(stats);
        }

        [HttpGet("statistics/{partOfSpeech}")]
        public IActionResult GetStatisticsByPartOfSpeech(string partOfSpeech)
        {
            Console.WriteLine($"\n=== Retrieving Statistics for Part of Speech: {partOfSpeech} ===");
            var stats = WordAnalytics.GetWordsByPartOfSpeech(partOfSpeech);
            if (stats.Count == 0)
            {
                Console.WriteLine($"No statistics found for part of speech: {partOfSpeech}");
                return NotFound($"No statistics found for part of speech: {partOfSpeech}");
            }
            Console.WriteLine($"Found {stats.Count} words for {partOfSpeech}");
            return Ok(stats);
        }

        [HttpPost("reset-statistics")]
        public IActionResult ResetStatistics()
        {
            Console.WriteLine("\n=== Resetting Statistics ===");
            WordAnalytics.Reset();
            Console.WriteLine("Statistics have been reset");
            return Ok("Statistics have been reset");
        }
    }
}
