using Microsoft.AspNetCore.Mvc;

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
                            wordDef.PartOfSpeech.Add(meaning.Word);
                        }
                    }
                }

                response.WordDefinitions.Add(wordDef);

            }

            return Ok(response);
        }

        private async Task<DictionaryAPIResponse> GetWordInfoAsync(string word)
        {

        }

    }
}
