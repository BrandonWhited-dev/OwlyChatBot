using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace OwlyReaderAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DictionaryAPIController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.dictionary.dev/api/v2/entries/en/";

        public DictionaryAPIController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        // Text analyzer
        // This will be how we analyze the text input a user provides the system, and then determine what we send to the API.
        [HttpGet(Name = "analyze")]
        public async Task<IActionResult> AnalyzeText([FromBody] WordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.InputText))
            {
                return BadRequest("Input text is required for POS Tagging to occur.");
            }

            var response = new WordResponse { OriginalText = request.InputText };
            var words = request.InputText.Split(new[] { ' ', ',', '.', '?', '!', '/' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words) 
            {
                var apiResult = await GetWordInfoAsync(word.ToLower()); 
                var wordDef = new WordDefinition {  Word = word };

                if (apiResult != null)
                { 
                    foreach (var meaning in apiResult.Meanings)
                    {
                        if (IsRelevantPartOfSpeech(meaning.PartOfSpeech))
                        {
                            wordDef.PartsOfSpeech.Add(meaning.PartOfSpeech);
                        }
                    }
                }

                response.WordDefinitions.Add(wordDef);

            }

            return Ok(response);
        }
        // Physically grab the word and send it to the API, wait for its response,
        // and allow for the other methods to utilize the definition returned

        private async Task<DictionaryAPIResponse> GetWordInfoAsync(string word)
        {
            var response = await _httpClient.GetAsync($"{ BaseUrl }{ word }");

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<List<DictionaryAPIResponse>>(jsonResponse);
                return apiResponse?.FirstOrDefault();
            }

            return null;
        }

        // Identify parts of speech based on the criteria we are looking for. Ignore "the" "a", etc. 
        // This flag should help us narrow down what words we store for later.
        private bool IsRelevantPartOfSpeech(string partOfSpeech)
        {
            var relevantParts = new HashSet<string> { "verb", "adjective", "noun", "adverb" };
            return relevantParts.Contains(partOfSpeech.ToLower());
        }

        // Constructor for API response
        public class DictionaryAPIResponse
        {
            public string Word { get; set; }
            public List<Meaning> Meanings { get; set; }
        }
        // constructor for meaning 
        public class Meaning
        {
            public string PartOfSpeech { get; set; }
        }

    }
}
