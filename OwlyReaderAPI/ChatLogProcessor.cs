namespace OwlyReaderAPI
{
using OwlyReaderAPI.Controllers;
using System.Text.Json;


    // The Chatlog Processor's primary function is to process the JSON object sent over from the monolith, so that it targets the following:
    // - Only targets User inputs, i.e. identifies content assigned to anyone with the role: User
    // - Grabs the content from the entire chatlog, concatinates it into one string, and passes that string to the Dictionary API controller
public class ChatLogProcessor
    {
        public static string ExtractUserMessages( string jsonPayload )
        {
            try
            {
                using var doc = JsonDocument.Parse(jsonPayload);

                var messages = doc.RootElement.GetProperty("messages").EnumerateArray();

                var userMessages = messages
                    .Where(m => m.GetProperty("role").GetString() == "user")
                    .Select(m => m.GetProperty("content").GetString())
                    .Where(content => !string.IsNullOrEmpty(content));


                return string.Join(" ", userMessages); //This is where we concatinate all of the messages into one.
            }
            catch (JsonException ex) 
            { 
                Console.WriteLine($"[ERROR] JSON Parsing Failed: {ex.Message}");
                return string.Empty;
            }
        }
    }
}
