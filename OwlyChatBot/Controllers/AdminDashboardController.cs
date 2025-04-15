using Microsoft.AspNetCore.Mvc;
using OwlyChatBot.Services;
using OwlyChatBot.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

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
                return View("Error", new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }

            return View(data);
        }
    }
}
