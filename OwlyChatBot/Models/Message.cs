namespace OwlyChatBot.Models
{
    /// <summary>
    /// Roles that are dictated by chat gpt's api
    ///     system: the initial message that sets the purpose of the chatbot
    ///     assistant: the responses from ChatGPT
    ///     user: the messages user sends to ChatGPT
    /// </summary>
    public enum Roles
    {
        system,
        assistant,
        user
    }
    /// <summary>
    /// Holds the data for a message sent or recieved
    /// </summary>
    public class Message
    {
        private Roles role;
        private string content;

        public Roles Role { get { return role; } set { role = value; } }
        public string Content { get { return content; } set { content = value; } }

        public Message() { }
        public Message(Roles role, string content)
        {
            this.role = role;
            this.content = content;
        }
    }
}
