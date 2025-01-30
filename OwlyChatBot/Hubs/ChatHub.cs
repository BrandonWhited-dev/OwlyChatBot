using Microsoft.AspNetCore.SignalR;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

/// <summary>
/// This Class will manage the state of the chat log using SignalR
/// </summary>
public class ChatHub : Hub
{
    private readonly HttpClient _httpClient;
    private readonly string _openAiApiKey = ""; // Store securely!

    /// <summary>
    /// Sets up the HttpClient 
    /// </summary>
    /// <param name="httpClient"></param>
    public ChatHub(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Async method for the user to send a message in the chat. 
    /// </summary>
    /// <param name="user">Users name. (Temple Student, Owly)</param>
    /// <param name="message">The actual content of the message.</param>
    /// <returns></returns>
    public async Task SendMessage(string user, string message)
    {
        // Send user message to all clients
        await Clients.All.SendAsync("ReceiveMessage", user, message);

        // Call OpenAI API
        string chatGptResponse = await GetChatGptResponse(message);

        // Send ChatGPT response back to clients
        await Clients.All.SendAsync("ReceiveMessage", "Owly", chatGptResponse);
    }

    /// <summary>
    /// Sends the users message to chatgpt and recieves the response.
    /// </summary>
    /// <param name="userMessage">The users message</param>
    /// <returns>Chat GPT's response in a string.</returns>
    private async Task<string> GetChatGptResponse(string userMessage)
    {
        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "system", content = "Your name is Owly, and you are a supportive mental health assistant. You provide kind, helpful, and encouraging responses." },
                new { role = "user", content = userMessage }
            }
        };

        var requestJson = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _openAiApiKey);

        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        if (!response.IsSuccessStatusCode) return "Error: Unable to get response from ChatGPT.";

        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
    }
}
