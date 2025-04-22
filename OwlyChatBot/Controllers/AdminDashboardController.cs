using Microsoft.AspNetCore.Mvc;
using OwlyChatBot.Services;
using OwlyChatBot.Models;
using System.Diagnostics;
using System.Linq;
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

            //session duration information 
            var durations = ReadSession.GetSessionDurations();
            if (durations != null && durations.Count > 0)
            {
                double avgSeconds = durations.Average();
                int roundedTotal = (int)Math.Round(avgSeconds);

                data.AverageSessionDuration = TimeSpan.FromSeconds(roundedTotal).ToString(@"hh\:mm\:ss");
            }
            else
            {
                data.AverageSessionDuration = "00:00:00";
            }

            return View(data);
        }
    }
}
