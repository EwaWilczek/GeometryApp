using Microsoft.AspNetCore.Mvc;
using ResourceManager.Core.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace ResourceManager.UI.Controllers
{
    public class ResourcesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ResourcesController> _logger;

        public ResourcesController(IHttpClientFactory httpClientFactory, ILogger<ResourcesController> logger)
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
                var resources = await client.GetFromJsonAsync<List<Resource>>("api/resources");
                return View(resources ?? new List<Resource>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania zasobów");
                return View(new List<Resource>());
            }
        }

        public async Task<IActionResult> Create()
        {
            await LoadUsers();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Resource resource)
        {
            try
            {
                var client = CreateClient();
                resource.LastModified = DateTime.UtcNow;
                var response = await client.PostAsJsonAsync("api/resources", resource);
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Zasób został dodany pomyślnie!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["Error"] = "Nie udało się dodać zasobu.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas tworzenia zasobu");
                TempData["Error"] = "Wystąpił błąd: {ex.Message}";
            }
            
            await LoadUsers();
            return View(resource);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var client = CreateClient();
                var resource = await client.GetFromJsonAsync<Resource>("api/resources/{id}");
                
                if (resource == null)
                {
                    return NotFound();
                }
                
                await LoadUsers();
                return View(resource);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania zasobu {id}", id);
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Resource resource)
        {
            if (id != resource.Id)
            {
                return BadRequest();
            }

            try
            {
                var client = CreateClient();
                resource.LastModified = DateTime.UtcNow;
                var response = await client.PutAsJsonAsync("api/resources/{id}", resource);
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Zasób został zaktualizowany!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["Error"] = "Nie udało się zaktualizować zasobu.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas aktualizacji zasobu {id}", id);
                TempData["Error"] = "Wystąpił błąd: {ex.Message}";
            }
            
            await LoadUsers();
            return View(resource);
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = CreateClient();
                var resource = await client.GetFromJsonAsync<Resource>("api/resources/{id}");
                
                if (resource == null)
                {
                    return NotFound();
                }
                
                return View(resource);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania zasobu {id}", id);
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var client = CreateClient();
                var response = await client.DeleteAsync("api/resources/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Zasób został usunięty!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["Error"] = "Nie udało się usunąć zasobu.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas usuwania zasobu {id}", id);
                TempData["Error"] = "Wystąpił błąd: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadUsers()
        {
            try
            {
                var client = CreateClient();
                var users = await client.GetFromJsonAsync<List<User>>("api/users");
                ViewBag.Users = users ?? new List<User>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania użytkowników");
                ViewBag.Users = new List<User>();
            }
        }
    }
}
