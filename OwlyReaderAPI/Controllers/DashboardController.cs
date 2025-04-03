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
        public IActionResult GetDashboardData()
        {
            var data = service.GetDashboardData();
            return Ok(data);
        }
    }
}
