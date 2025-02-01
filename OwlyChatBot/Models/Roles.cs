namespace OwlyChatBot.Models
{
    /// <summary>
    /// Roles that are dictated by ChatGPT's API.
    /// - system: The initial message setting the purpose of the chatbot.
    /// - assistant: The responses from ChatGPT (Owly).
    /// - user: The messages the user sends to ChatGPT.
    /// </summary>
    public enum Roles
    {
        system,
        assistant,
        user
    }
}