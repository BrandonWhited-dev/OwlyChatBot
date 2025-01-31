namespace OwlyChatBot.Models
{
    /// <summary>
    /// Represents the entire conversation log between the user and the assistant (ChatGPT).
    /// </summary>
    public class ChatLog
    {
        /// <summary>
        /// The model used for the chat (e.g., "gpt-3.5-turbo").
        /// </summary>
        public string Model { get; } = "gpt-3.5-turbo";

        /// <summary>
        /// The list of messages in the conversation.
        /// </summary>
        public List<Message> Messages { get; } = new List<Message>();

        // Default constructor for ChatLog.
        public ChatLog() { }

        /// <summary>
        /// Adds a message to the chat log.
        /// </summary>
        /// <param name="message">The message to add to the chat log.</param>
        public void AddMessage(Message message)
        {
            Messages.Add(message);
        }
    }
}
