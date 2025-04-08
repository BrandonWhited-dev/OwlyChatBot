using OwlyChatBot.Models;
using OwlyChatBot.Models.Dashboard;
using System.Text.Json;

namespace OwlyChatBot.Services
{
    public class DashboardAPIClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _dashboardApiLink;
        private readonly ILogger<DashboardAPIClient> _logger;

        public DashboardAPIClient(HttpClient httpClient, IConfiguration config, ILogger<DashboardAPIClient> logger)
        {
            _httpClient = httpClient;
            _dashboardApiLink = config["OwlyReaderAPI:DashboardAPI"];
            _logger = logger;
        }

        public async Task<DashboardDTO?> GetDashboardDataAsync()
        {
            try
            {
                var url = _dashboardApiLink + "/dashboarddata";
                _logger.LogInformation("Sending request to: {Url}", url);
                _logger.LogInformation("DashboardAPI base URL loaded: {BaseUrl}", _dashboardApiLink);
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Request to {Url} failed with status code {StatusCode}", url, response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Received response: {Content}", content);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<DashboardDTO>(content, options);

                if (result == null)
                {
                    _logger.LogWarning("Deserialized DashboardDTO is null.");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while calling DashboardAPI");
                return null;
            }
        }
    }
}
