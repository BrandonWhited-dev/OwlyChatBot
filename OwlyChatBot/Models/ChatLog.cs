namespace OwlyChatBot.Models
{
    public class ChatLog
    {
        private string model = "gpt-3.5-turbo";
        private List<Message> messages = new List<Message>();

        public string Model { get {  return model; } }
        public List<Message> Messages { get { return messages; } }

        public ChatLog() { }

        public void AddMessage(Message message)
        {
            messages.Add(message);
        }
    }
}
