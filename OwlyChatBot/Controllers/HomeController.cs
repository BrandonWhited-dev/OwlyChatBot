using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OwlyChatBot.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;

namespace OwlyChatBot.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;
        private readonly string _owlyResourceAPILink;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
            _owlyResourceAPILink = configuration["OwlyResourceAPI:ApiLink"]; // Retrieve Resource API link securely from appsettings.json or environment variables
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Resource()
        {
            // call the api and give data via tempdata to the view

            ListOfResources resources = GetListOfResources().Result;
            string data = JsonSerializer.Serialize(resources);
            TempData["Resources"] = data;

            return View();
        }

        public async Task<ListOfResources> GetListOfResources()
        {
            try
            {
                var response = await _httpClient.GetAsync(_owlyResourceAPILink + "/GetResources");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ListOfResources>(json);
            }
            catch (Exception ex)
            {
                return new ListOfResources();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
       
    }
}
