using Microsoft.AspNetCore.Mvc;
using OwlyReaderAPI.Services;
using OwlyReaderAPI;


namespace OwlyReaderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : Controller
    {

        private readonly DashboardData service;

        public DashboardController()
        {
            service = new DashboardData();
        }

        [HttpGet("dashboarddata")]
        public IActionResult GetDashboardData([FromQuery] string pos)
        {
            var data = service.GetDashboardData(pos);
            return Ok(data);
        }
    }
}
