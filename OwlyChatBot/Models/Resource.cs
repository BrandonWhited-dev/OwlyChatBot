using System.Text.Json.Serialization;

namespace OwlyChatBot.Models
{
    public class Resource
    {
        [JsonPropertyName("resourceID")]
        public int? ResourceID { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("link")]
        public string Link { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        public Resource(int? resourceID, string name, string link, string? description = null)
        {
            ResourceID = resourceID;
            Name = name;
            Link = link;
            Description = description;
        }

        public Resource() { } // Required for deserialization
    }
}
