namespace OwlyChatBot.Models
{
    /// <summary>
    /// Represents a single message in the conversation, either from the user or the assistant (ChatGPT).
    /// </summary>
    public class Message
    {
        /// <summary>
        /// The role of the sender (system, user, assistant).
        /// </summary>
        public Roles Role { get; set; }

        /// <summary>
        /// The content of the message.
        /// </summary>
        public string Content { get; set; }

        // Default constructor for Message.
        public Message() { }

        // Constructor to initialize the Message with a role and content.
        public Message(Roles role, string content)
        {
            Role = role;
            Content = content;
        }
    }
}
