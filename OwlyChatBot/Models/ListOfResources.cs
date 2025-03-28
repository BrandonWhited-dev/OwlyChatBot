using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OwlyChatBot.Models
{
    /// <summary>
    /// Represents a collection of support resources that can be referenced in conversation.
    /// Includes methods for adding and formatting the list for display.
    /// </summary>
    public class ListOfResources
    {
        /// <summary>
        /// A list of Resource objects. Serialized as "resources" in JSON.
        /// </summary>
        [JsonPropertyName("resources")]
        public List<Resource> Resources { get; set; } = new List<Resource>();

        /// <summary>
        /// Default constructor required for deserialization or empty initialization.
        /// </summary>
        public ListOfResources() { }

        /// <summary>
        /// Constructs a ListOfResources with a predefined list of Resource objects.
        /// </summary>
        /// <param name="resources">The initial list of resources.</param>
        public ListOfResources(List<Resource> resources)
        {
            Resources = resources;
        }

        /// <summary>
        /// Adds a single Resource to the list.
        /// </summary>
        /// <param name="resource">The resource to be added.</param>
        public void AddResource(Resource resource)
        {
            Resources.Add(resource);
        }

        /// <summary>
        /// Converts the resource list into a formatted string for use in prompts or debugging.
        /// Each resource is listed as: [name, description, link].
        /// </summary>
        /// <returns>A formatted string describing all resources.</returns>
        public override string ToString()
        {
            string resourcesString = "\nThese are the resources that you can pull from at Temple University. You will use them if a student asks for resources or shows signs of needing said resources. You will only suggest the National Suicide Hotline if the conversation moves to suicidal ideation. They are organized as [name, description, link]:\n";
            foreach (Resource r in Resources)
            {
                resourcesString += $"[{r.Name}, {r.Description}, {r.Link}]\n";
            }
            return resourcesString;
        }
    }
}
