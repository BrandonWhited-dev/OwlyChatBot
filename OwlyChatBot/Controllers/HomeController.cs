using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OwlyChatBot.Models;
using System.Text.Json;

namespace OwlyChatBot.Controllers
{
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
            // TODO: call the api and give data via tempdata to the view
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
