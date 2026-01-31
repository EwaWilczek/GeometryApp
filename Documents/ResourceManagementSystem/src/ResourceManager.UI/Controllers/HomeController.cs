using Microsoft.AspNetCore.Mvc;
using ResourceManager.Core.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace ResourceManager.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IHttpClientFactory httpClientFactory, ILogger<HomeController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7001");
                
                var resources = await client.GetFromJsonAsync<List<Resource>>("api/resources");
                var users = await client.GetFromJsonAsync<List<User>>("api/users");
                
                ViewBag.Users = users ?? new List<User>();
                return View(resources ?? new List<Resource>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania danych");
                ViewBag.Users = new List<User>();
                return View(new List<Resource>());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
