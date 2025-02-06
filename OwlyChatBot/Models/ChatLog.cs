using System.Collections.Generic;
using System.Text.Json;

namespace OwlyChatBot.Models
{
    /// <summary>
    /// Represents the entire conversation log between the user and the assistant (ChatGPT).
    /// Contains the chat history and handles serialization for API communication.
    /// </summary>
    public class ChatLog
    {
        /// <summary>
        /// The model used for the chat ("gpt-3.5-turbo").
        /// This is the fixed model for the conversation.
        /// </summary>
        private string model = "gpt-3.5-turbo";

        private Session currentSession;

        public Session CurrentSession
        {
            get { return currentSession; }
        }

        // Public getter for accessing the model name
        public string Model { get => model; }

        /// <summary>
        /// The list of messages in the conversation.
        /// </summary>
        private List<Message> messages = new List<Message>();

        // Public getter for accessing the messages list
        public List<Message> Messages { get => messages; }

        //  TODO: refine initial prompt
        //  TODO: add reourses to prompt
        /// <summary>
        /// Default constructor for ChatLog.
        /// Initializes the conversation with a system message setting the bot's identity.
        /// </summary>
        public ChatLog()
        {
            // Add a system message to introduce the bot and its purpose.
            messages.Add(new Message(Roles.system, "Your name is Owly. You are a mental health chatbot for Temple University. If during the conversation you think a student needs professional help, link them to https://temple.edu"));
            // Start session
            currentSession = new Session();
        }

        /// <summary>
        /// Adds a message to the chat log.
        /// This method allows new messages (either user or assistant) to be appended to the conversation history.
        /// </summary>
        /// <param name="message">The message to add to the chat log.</param>
        public void AddMessage(Message message)
        {
            messages.Add(message);
        }

        /// <summary>
        /// Serializes the chat log into a JSON format suitable for the OpenAI API.
        /// The format is adjusted to meet the API's expected input structure.
        /// </summary>
        /// <returns>A JSON string representing the chat history, including model and message roles/content.</returns>
        public string SerializeForChatGPT()
        {
            // Prepare an anonymous object to match the API's request format
            var requestBody = new
            {
                model = Model,  // The model used for the conversation (e.g., "gpt-3.5-turbo")
                messages = Messages.Select(m => new { role = m.Role.ToString(), content = m.Content })  // Map each message to the expected API format (role and content)
            };

            // Serialize the object into JSON with camelCase naming convention for the property names
            return JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase  // Ensures the JSON uses camelCase (e.g., "role" instead of "Role")
            });
        }
    }
}
