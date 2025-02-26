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
            //return ReadResources.ReadLimited();
            ListOfResources testList = new ListOfResources(new List<Resource>
            {
                new Resource(null, "Library", "https://library.temple.edu", "Main University Library"),
                new Resource(null, "Tutoring", "https://tutoring.temple.edu", "Free tutoring services"),
                new Resource(null, "Gym", "https://campusrecreation.temple.edu", "University Gym"),
                new Resource(null, "Career Services", "https://career.temple.edu", "Career support and internships")
            });
            return testList;
        }
        [HttpGet("GetResources")]
        public ListOfResources GetResources()
        {
            // TODO: Call Stored Procedure GetResources
            //return ReadResources.ReadAll();
            // testList
            ListOfResources testList = new ListOfResources(new List<Resource>
            {
                new Resource(null, "Library", "https://library.temple.edu", "Main University Library"),
                new Resource(null, "Tutoring", "https://tutoring.temple.edu", "Free tutoring services"),
                new Resource(null, "Gym", "https://campusrecreation.temple.edu", "University Gym"),
                new Resource(null, "Career Services", "https://career.temple.edu", "Career support and internships")
            });
            return testList;
        }
    }
}
