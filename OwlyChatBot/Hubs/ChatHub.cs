using Microsoft.AspNetCore.SignalR;
using System.Text.Json;
using System.Text;
using OwlyChatBot.Models; // Import the Models namespace

public class ChatHub : Hub
{
    private readonly HttpClient _httpClient;

    // Dictionary to store message history per connection (or user)
    private static Dictionary<string, ChatLog> userChatHistory = new Dictionary<string, ChatLog>();

    /// <summary>
    /// Constructor for the ChatHub. Initializes the HttpClient for making API calls to OpenAI.
    /// </summary>
    /// <param name="httpClient">The HTTP client to interact with external APIs (e.g., OpenAI).</param>
    public ChatHub(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Called when a client connects to the Hub. Sends the message history of the user (if any) to the newly connected client.
    /// </summary>
    /// <returns>A Task representing the asynchronous operation.</returns>
    public override Task OnConnectedAsync()
    {
        // Send the message history to the newly connected client
        if (userChatHistory.ContainsKey(Context.ConnectionId))
        {
            foreach (var msg in userChatHistory[Context.ConnectionId].Messages)
            {
                Clients.Caller.SendAsync("ReceiveMessage", msg.Role.ToString(), msg.Content);
            }
        }
        return base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a user sends a message. It stores the message in the user's history, sends it to all clients, 
    /// and then calls the ChatGPT API to get a response based on the conversation history.
    /// </summary>
    /// <param name="user">The name of the user sending the message.</param>
    /// <param name="message">The content of the message being sent.</param>
    /// <returns>A Task representing the asynchronous operation.</returns>
    public async Task SendMessage(string user, string message)
    {
        // Add the user message to the chat log (based on connection ID)
        var newMessage = new Message { Role = Roles.user, Content = message };

        // Store the message for this user
        if (!userChatHistory.ContainsKey(Context.ConnectionId))
        {
            userChatHistory[Context.ConnectionId] = new ChatLog();
        }

        userChatHistory[Context.ConnectionId].AddMessage(newMessage);

        // Send the new message to all connected clients
        await Clients.All.SendAsync("ReceiveMessage", user, message);

        // Get the full conversation history for this user (all user and bot messages)
        var conversationHistory = userChatHistory[Context.ConnectionId];

        // Prepare the conversation for ChatGPT API (sending both user and bot messages)
        string chatGptResponse = await GetChatGptResponse(conversationHistory);

        // Send ChatGPT response back to all clients
        await Clients.All.SendAsync("ReceiveMessage", "Owly", chatGptResponse);
    }

    /// <summary>
    /// Sends the user's message history to the ChatGPT API to get a response, including both user and bot messages.
    /// </summary>
    /// <param name="conversationHistory">The list of messages from the user and the bot.</param>
    /// <returns>The response from the ChatGPT API as a string.</returns>
    private async Task<string> GetChatGptResponse(ChatLog conversationHistory)
    {
        // Prepare the list of messages for ChatGPT (user and bot messages)
        var messages = new List<object>();

        foreach (var msg in conversationHistory.Messages)
        {
            messages.Add(new { role = msg.Role.ToString(), content = msg.Content });
        }

        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = messages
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
