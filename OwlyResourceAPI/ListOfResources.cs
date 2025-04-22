using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OwlyResourceAPI
{
    /// <summary>
    /// Represents a list of Resource objects used in the OwlyResourceAPI.
    /// Provides methods for constructing and modifying the list.
    /// </summary>
    public class ListOfResources
    {
        /// <summary>
        /// A collection of Resource objects.
        /// Serialized as "resources" in JSON.
        /// </summary>
        [JsonPropertyName("resources")]
        public List<Resource> Resources { get; set; } = new List<Resource>();

        /// <summary>
        /// Default constructor required for deserialization or empty initialization.
        /// </summary>
        public ListOfResources() { }

        /// <summary>
        /// Constructs a ListOfResources with an initial list of Resource objects.
        /// </summary>
        /// <param name="resources">A list of resources to initialize the collection with.</param>
        public ListOfResources(List<Resource> resources)
        {
            Resources = resources;
        }

        /// <summary>
        /// Adds a single Resource to the Resources list.
        /// </summary>
        /// <param name="resource">The Resource object to add.</param>
        public void AddResource(Resource resource)
        {
            Resources.Add(resource);
        }
    }
}
