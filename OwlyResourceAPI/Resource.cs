using System.Text.Json.Serialization;

namespace OwlyResourceAPI
{
    /// <summary>
    /// Represents a single support resource with identifying information, name, link, and optional description.
    /// </summary>
    public class Resource
    {
        /// <summary>
        /// The unique ID of the resource.
        /// Nullable to support optional assignment during deserialization.
        /// </summary>
        [JsonPropertyName("resourceID")]
        public int? ResourceID { get; set; }

        /// <summary>
        /// The display name of the resource.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// The URL link to access the resource.
        /// </summary>
        [JsonPropertyName("link")]
        public string Link { get; set; }

        /// <summary>
        /// A short description of what the resource provides.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Constructs a Resource with optional ID and description.
        /// </summary>
        /// <param name="resourceID">The resource's unique identifier.</param>
        /// <param name="name">The name of the resource.</param>
        /// <param name="link">The link to the resource.</param>
        /// <param name="description">An optional description of the resource.</param>
        public Resource(int? resourceID, string name, string link, string? description = null)
        {
            ResourceID = resourceID;
            Name = name;
            Link = link;
            Description = description;
        }

        /// <summary>
        /// Default constructor required for JSON deserialization.
        /// </summary>
        public Resource() { }
    }
}
