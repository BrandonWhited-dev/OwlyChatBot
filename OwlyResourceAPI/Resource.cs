namespace OwlyResourceAPI
{
    public class Resource
    {
        private int? resourceID;
        private string name;
        private string link;
        private string? description;

        public int? ResourceID
        {
            get { return resourceID; }
        }
        public string Name
        {
            get { return name; }
        }
        public string Link
        {
            get { return link; }
        }
        public string? Description
        {
            get { return description; }
        }

        public Resource(int? resourceID, string name, string link, string? description)
        {
            this.resourceID = resourceID;
            this.name = name;
            this.link = link;
            this.description = description;
        }
        public Resource(int? resourceID, string name, string link)
        {
            this.resourceID = resourceID;
            this.name = name;
            this.link = link;
        }
    }
}
