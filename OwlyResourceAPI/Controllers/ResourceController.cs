using Microsoft.AspNetCore.Mvc;

namespace OwlyResourceAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ResourceController : Controller
    {
        [HttpGet("GetResourcesLimited")]
        public ListOfResources GetResourcesLimited()
        {
            // TODO: Call Stored Procedure GetResourcesLimited
            // testList
            ListOfResources testList = new ListOfResources();
            testList.addResource(new Resource(null, "name", "link"));
            testList.addResource(new Resource(null, "name", "link"));
            testList.addResource(new Resource(null, "name", "link"));
            return testList;
        }
        [HttpGet("GetTempleResources")]
        public ListOfResources GetResources()
        {
            // TODO: Call Stored Procedure GetResources
            // testList
            ListOfResources testList = new ListOfResources();
            testList.addResource(new Resource(null, "name", "link", "description"));
            testList.addResource(new Resource(null, "name", "link", "description"));
            testList.addResource(new Resource(null, "name", "link", "description"));
            testList.addResource(new Resource(null, "name", "link", "description"));
            return testList;
        }
    }
}
