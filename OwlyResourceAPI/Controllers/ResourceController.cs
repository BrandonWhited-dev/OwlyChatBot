using Microsoft.AspNetCore.Mvc;

namespace OwlyResourceAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ResourceController : Controller
    {
        [HttpGet("GetTempleResourcesLimited")]
        public ListOfResources GetResourcesLimited()
        {
            //call db 
            //return ListOfResources
            //Test
            ListOfResources testList = new ListOfResources();
            testList.addResource(new Resource(null, "name", "link"));
            testList.addResource(new Resource(null, "name", "link"));
            testList.addResource(new Resource(null, "name", "link"));
            return testList;
        }
        [HttpGet("GetTempleResources")]
        public ListOfResources GetResources()
        {
            //call db 
            //return ListOfResources
            //Test
            ListOfResources testList = new ListOfResources();
            testList.addResource(new Resource(null, "name", "link", "description"));
            testList.addResource(new Resource(null, "name", "link", "description"));
            testList.addResource(new Resource(null, "name", "link", "description"));
            testList.addResource(new Resource(null, "name", "link", "description"));
            return testList;
        }
    }
}
