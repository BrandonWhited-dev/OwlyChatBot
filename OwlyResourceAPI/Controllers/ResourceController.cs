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
            // Call Stored Procedure GetResourcesLimited
            return ReadResources.ReadLimited();
        }
        [HttpGet("GetResources")]
        public ListOfResources GetResources()
        {
            // Call Stored Procedure GetResources
            return ReadResources.ReadAll();
        }
    }
}
