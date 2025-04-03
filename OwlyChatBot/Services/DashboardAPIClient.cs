using OwlyChatBot.Models;
using OwlyChatBot.Models.Dashboard;
using System.Text.Json;

namespace OwlyChatBot.Services
{
    public class DashboardAPIClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _dashboardApiLink;

        public DashboardAPIClient(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _dashboardApiLink = config["OwlyReaderAPI:ApiLink"];
        }

        public async Task<DashboardDTO?> GetDashboardDataAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_dashboardApiLink + "/dashboarddata");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<DashboardDTO>(json, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Dashboard API call failed: " + ex.Message);
                return null;
            }
        }
    }
}
