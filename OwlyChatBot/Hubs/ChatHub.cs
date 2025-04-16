using Microsoft.AspNetCore.SignalR;
using System.Text.Json;
using System.Text;
using OwlyChatBot.Models;

public class ChatHub : Hub
{
    private readonly HttpClient _httpClient;
    // Ask for an API key to put in your app settings
    private readonly string _openAiApiKey;
    private readonly string _owlyResourceAPILink;
    private readonly string _owlyReaderAPILink;

    // Dictionary to store message history per connection (or user)
    private static Dictionary<string, ChatLog> userChatHistory = new Dictionary<string, ChatLog>();

    /// <summary>
    /// Constructor for the ChatHub. Initializes the HttpClient for making API calls to OpenAI.
    /// </summary>
    /// <param name="httpClient">The HTTP client to interact with external APIs (e.g., OpenAI).</param>
    public ChatHub(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _openAiApiKey = configuration["OpenAI:ApiKey"]; // Retrieve API key securely from appsettings.json or environment variables
        _owlyResourceAPILink = configuration["OwlyResourceAPI:ApiLink"]; // Retrieve Resource API link securely from appsettings.json or environment variables
        _owlyReaderAPILink = configuration["OwlyReaderAPI:ApiLink"]; // Retrieve Reader API link securely from appsettings.json or environment variables
    }

    /// <summary>
    /// Called when a client connects to "the Hun" ;) Sends the message history of the user (if any) to the newly connected client.
    /// </summary>
    /// <returns>A Task representing the asynchronous operation.</returns>
    public override async Task OnConnectedAsync()
    {
        string connectionId = Context.ConnectionId;

        // Initialize chat log for the user if it doesn't exist
        if (!userChatHistory.ContainsKey(connectionId))
        {
            var resources = GetListOfResources().Result;
            ChatLog newChatLog;
            if (resources != null)
            {
                newChatLog = new ChatLog(resources.ToString());
            }
            else
            {
                newChatLog = new ChatLog();
            }
            userChatHistory[connectionId] = newChatLog;
        }

        ChatLog chatLog = userChatHistory[connectionId];

        // Send an empty user message to trigger an automatic bot response
        chatLog.AddMessage(new Message(Roles.user, ""));

        // Get ChatGPT response based on just the system message
        string chatGptResponse = await GetChatGptResponse(chatLog);

        // Add response to chat history
        chatLog.AddMessage(new Message(Roles.assistant, chatGptResponse));

        // Send bot's initial message to the user
        await Clients.Caller.SendAsync("ReceiveMessage", "Owly", chatGptResponse);

        await base.OnConnectedAsync();
    }
    public async Task<ListOfResources> GetListOfResources()
    {
        try
        {
            var response = await _httpClient.GetAsync(_owlyResourceAPILink + "/GetResources");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ListOfResources>(json);
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    /// <summary>
    /// Called when a user sends a message. 
    /// It stores the message in the user's history, sends it to all clients, 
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
        await Clients.Caller.SendAsync("ReceiveMessage", user, message);

        // Get the full conversation history for this user (all user and bot messages)
        var conversationHistory = userChatHistory[Context.ConnectionId];

        // Prepare the conversation for ChatGPT API (sending both user and bot messages)
        string chatGptResponse = await GetChatGptResponse(conversationHistory);

        // Add response to chat history
        userChatHistory[Context.ConnectionId].AddMessage(new Message(Roles.assistant, chatGptResponse));

        // Send ChatGPT response back to all clients (or use Clients.Caller for private messages)
        await Clients.Caller.SendAsync("ReceiveMessage", "Owly", chatGptResponse);
    }

    /// <summary>
    /// Sends the user's message history to the ChatGPT API to get a response, including system, user, and assistant.
    /// </summary>
    /// <param name="conversationHistory">The list of messages from the system, user and the bot.</param>
    /// <returns>The response from the ChatGPT API as a string.</returns>
    private async Task<string> GetChatGptResponse(ChatLog conversationHistory)
    {
        // Serialize the conversation history to JSON for API request
        var requestJson = conversationHistory.SerializeForChatGPT();
        var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

        // Set the authorization header for OpenAI API (authentication with API key)
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _openAiApiKey);

        // Send the request to OpenAI API
        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

        if (!response.IsSuccessStatusCode)
        {
            // Log the error details for debugging purposes (optional)
            return "Error: Unable to get response from ChatGPT.";
        }

        var responseJson = await response.Content.ReadAsStringAsync();

        // Parse the JSON response and extract the ChatGPT message
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
    }

    /// <summary>
    /// Called when a client disconnects from the hub. This method is triggered when the user closes the browser tab, 
    /// loses connection, or disconnects manually.
    /// </summary>
    /// <param name="exception">The exception that caused the disconnection. Necessary for the base. </param>
    /// <returns>A Task representing the asynchronous operation.</returns>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Retrieve the unique connection ID of the disconnected client
        string connectionId = Context.ConnectionId;
        // Gets chat log
        ChatLog chatLog = userChatHistory[connectionId];
        // End session
        chatLog.CurrentSession.End();

        // display chatlog to console
        Console.WriteLine($"Client with connection ID {connectionId} has disconnected.");
        Console.WriteLine(chatLog.CurrentSession.StartTime.ToString());
        Console.WriteLine(chatLog.CurrentSession.EndTime.ToString());
        foreach (var message in chatLog.Messages)
        {
            Console.WriteLine(message.Content);
        }

        // Send chat log to OwlyStringReaderAPI
        var requestJson = chatLog.SerializeForChatGPT();
        var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(_owlyReaderAPILink + "analyze-json", content);
        Console.WriteLine(response);

        // Send session data to DB for start and end time
        Console.WriteLine("Write Session to DB...");
        WriteSession.CreateNew(chatLog.CurrentSession);

        Console.ReadLine();

        // I am overriding the method, but I still one the proper cleanup to happen on disconnect from base.
        await base.OnDisconnectedAsync(exception);
    }

}
