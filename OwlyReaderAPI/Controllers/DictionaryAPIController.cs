using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using OwlyReaderAPI;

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
            var response = new WordResponse { OriginalText = inputText };
            var words = inputText.Split(new[] { ' ', ',', '.', '?', '!', '/' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                var apiResult = await GetWordInfoAsync(word.ToLower());
                var wordDef = new WordDefinition { Word = word };

                if (apiResult?.Meanings != null)
                {
                    var uniquePartsOfSpeech = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var meaning in apiResult.Meanings)
                    {
                        Console.WriteLine($"[DEBUG] Found Part of Speech: {meaning.PartOfSpeech} for {word}");
                        if (IsRelevantPartOfSpeech(meaning.PartOfSpeech))
                        {
                            uniquePartsOfSpeech.Add(meaning.PartOfSpeech);
                        }
                    }
                    wordDef.PartsOfSpeech.AddRange(uniquePartsOfSpeech);
                }
                response.WordDefinitions.Add(wordDef);
            }
            return Ok(response);
        }
        // Physically grab the word and send it to the API, wait for its response,
        // and allow for the other methods to utilize the definition returned

        private async Task<DictionaryAPIResponse?> GetWordInfoAsync(string word)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}{word}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API response for '{word}': {jsonResponse}");
                    return JsonSerializer.Deserialize<List<DictionaryAPIResponse>>(jsonResponse)?.FirstOrDefault();

                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error contacting Dictionary API: {ex.Message}");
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
    }
}
