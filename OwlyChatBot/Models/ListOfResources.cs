using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OwlyChatBot.Models
{
    public class ListOfResources
    {
        [JsonPropertyName("resources")]
        public List<Resource> Resources { get; set; } = new List<Resource>();

        public ListOfResources() { }

        public ListOfResources(List<Resource> resources)
        {
            Resources = resources;
        }

        public void AddResource(Resource resource)
        {
            Resources.Add(resource);
        }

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


