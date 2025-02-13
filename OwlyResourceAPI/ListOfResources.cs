namespace OwlyResourceAPI
{
    public class ListOfResources
    {
        private List<Resource> resources;

        public List<Resource> Resources
        {
            get { return resources; }
        }

        public ListOfResources(List<Resource> resources)
        {
            this.resources = resources;
        }
        public ListOfResources()
        {
            this.resources = new List<Resource>();
        }

        public void addResource(Resource resource)
        {
            resources.Add(resource);
        }
    }
}
