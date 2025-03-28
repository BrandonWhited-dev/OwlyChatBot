using Microsoft.AspNetCore.Mvc;

namespace OwlyResourceAPI.Controllers
{
    /// <summary>
    /// API controller for retrieving resources from the OwlyResourceAPI.
    /// Handles HTTP GET requests for both limited and full resource sets.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class ResourceController : Controller
    {
        /// <summary>
        /// Retrieves a limited set of resources.
        /// Invokes the stored procedure 'GetResourcesLimited'.
        /// </summary>
        /// <returns>A <see cref="ListOfResources"/> containing a subset of available resources.</returns>
        [HttpGet("GetResourcesLimited")]
        public ListOfResources GetResourcesLimited()
        {
            // Call Stored Procedure GetResourcesLimited
            return ReadResources.ReadLimited();
        }

        /// <summary>
        /// Retrieves all available resources.
        /// Invokes the stored procedure 'GetResources'.
        /// </summary>
        /// <returns>A <see cref="ListOfResources"/> containing all resources in the database.</returns>
        [HttpGet("GetResources")]
        public ListOfResources GetResources()
        {
            // Call Stored Procedure GetResources
            return ReadResources.ReadAll();
        }
    }
}
