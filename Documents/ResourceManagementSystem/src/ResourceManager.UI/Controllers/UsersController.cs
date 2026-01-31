using Microsoft.AspNetCore.Mvc;
using ResourceManager.Core.Models;
using System.Net.Http.Json;

namespace ResourceManager.UI.Controllers
{
    public class UsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IHttpClientFactory httpClientFactory, ILogger<UsersController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7001");
            return client;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = CreateClient();
                var users = await client.GetFromJsonAsync<List<User>>("api/users");
                return View(users ?? new List<User>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania użytkowników");
                return View(new List<User>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            try
            {
                var client = CreateClient();
                user.CreatedAt = DateTime.UtcNow;
                user.PasswordHash = "hashed_" + user.PasswordHash; // Prosty hash dla demo
                
                var response = await client.PostAsJsonAsync("api/users", user);
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Użytkownik został dodany!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["Error"] = "Nie udało się dodać użytkownika.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas tworzenia użytkownika");
                TempData["Error"] = "Wystąpił błąd: {ex.Message}";
            }
            
            return View(user);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var client = CreateClient();
                var user = await client.GetFromJsonAsync<User>("api/users/{id}");
                
                if (user == null)
                {
                    return NotFound();
                }
                
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania użytkownika {id}", id);
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            try
            {
                var client = CreateClient();
                var response = await client.PutAsJsonAsync("api/users/{id}", user);
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Użytkownik został zaktualizowany!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["Error"] = "Nie udało się zaktualizować użytkownika.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas aktualizacji użytkownika {id}", id);
                TempData["Error"] = "Wystąpił błąd: {ex.Message}";
            }
            
            return View(user);
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = CreateClient();
                var user = await client.GetFromJsonAsync<User>("api/users/{id}");
                
                if (user == null)
                {
                    return NotFound();
                }
                
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania użytkownika {id}", id);
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var client = CreateClient();
                var response = await client.DeleteAsync("api/users/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Użytkownik został usunięty!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["Error"] = "Nie udało się usunąć użytkownika.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas usuwania użytkownika {id}", id);
                TempData["Error"] = "Wystąpił błąd: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}
