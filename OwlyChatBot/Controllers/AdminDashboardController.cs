using Microsoft.AspNetCore.Mvc;
using OwlyChatBot.Services;

namespace OwlyChatBot.Controllers
{
    public class AdminDashboardController : Controller
    {

        private readonly DashboardAPIClient _apiClient;

        public AdminDashboardController(DashboardAPIClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _apiClient.GetDashboardDataAsync();
            if (data == null)
            {
                return View("Error");
            }

            return View(data);
        }
    }
}
