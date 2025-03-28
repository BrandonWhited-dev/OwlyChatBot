using System.Text.Json.Serialization;

namespace OwlyChatBot.Models
{
    /// <summary>
    /// Represents a support or reference resource, including its name, link, and optional description.
    /// </summary>
    public class Resource
    {
        /// <summary>
        /// The unique identifier for the resource. Nullable to allow flexibility in creation or deserialization.
        /// </summary>
        [JsonPropertyName("resourceID")]
        public int? ResourceID { get; set; }

        /// <summary>
        /// The display name of the resource.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// A URL or hyperlink to the resource content.
        /// </summary>
        [JsonPropertyName("link")]
        public string Link { get; set; }

        /// <summary>
        /// A brief description of the resource, if available.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Constructs a Resource with full property assignment.
        /// </summary>
        /// <param name="resourceID">The unique ID of the resource (nullable).</param>
        /// <param name="name">The name of the resource.</param>
        /// <param name="link">The URL link to the resource.</param>
        /// <param name="description">An optional description of the resource.</param>
        public Resource(int? resourceID, string name, string link, string? description = null)
        {
            ResourceID = resourceID;
            Name = name;
            Link = link;
            Description = description;
        }

        /// <summary>
        /// Parameterless constructor required for JSON deserialization.
        /// </summary>
        public Resource() { }
    }
}
