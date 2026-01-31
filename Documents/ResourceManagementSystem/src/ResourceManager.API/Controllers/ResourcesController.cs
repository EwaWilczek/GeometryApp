using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceManager.API.Data;
using ResourceManager.Core.Models;

namespace ResourceManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ResourcesController> _logger;

        public ResourcesController(ApplicationDbContext context, ILogger<ResourcesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/resources
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Resource>>> GetResources()
        {
            _logger.LogInformation("Pobieranie listy zasobów");
            return await _context.Resources
                .Include(r => r.AssignedToUser)
                .ToListAsync();
        }

        // GET: api/resources/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Resource>> GetResource(int id)
        {
            _logger.LogInformation($"Pobieranie zasobu o ID: {id}");
            var resource = await _context.Resources
                .Include(r => r.AssignedToUser)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resource == null)
            {
                _logger.LogWarning($"Nie znaleziono zasobu o ID: {id}");
                return NotFound(new { message = $"Zasób o ID {id} nie istnieje" });
            }

            return resource;
        }

        // POST: api/resources
        [HttpPost]
        public async Task<ActionResult<Resource>> CreateResource(Resource resource)
        {
            _logger.LogInformation($"Tworzenie nowego zasobu: {resource.Name}");
            
            resource.LastModified = DateTime.UtcNow;
            _context.Resources.Add(resource);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Utworzono zasób o ID: {resource.Id}");
            return CreatedAtAction(nameof(GetResource), new { id = resource.Id }, resource);
        }

        // PUT: api/resources/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateResource(int id, Resource resource)
        {
            if (id != resource.Id)
            {
                return BadRequest(new { message = "ID nie pasuje" });
            }

            _logger.LogInformation($"Aktualizacja zasobu o ID: {id}");
            resource.LastModified = DateTime.UtcNow;
            _context.Entry(resource).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Zaktualizowano zasób o ID: {id}");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ResourceExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/resources/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResource(int id)
        {
            _logger.LogInformation($"Usuwanie zasobu o ID: {id}");
            var resource = await _context.Resources.FindAsync(id);
            
            if (resource == null)
            {
                return NotFound();
            }

            _context.Resources.Remove(resource);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Usunięto zasób o ID: {id}");
            return NoContent();
        }

        // POST: api/resources/5/assign/3
        [HttpPost("{resourceId}/assign/{userId}")]
        public async Task<IActionResult> AssignResource(int resourceId, int userId)
        {
            _logger.LogInformation($"Przypisywanie zasobu {resourceId} do użytkownika {userId}");
            
            var resource = await _context.Resources.FindAsync(resourceId);
            var user = await _context.Users.FindAsync(userId);

            if (resource == null || user == null)
            {
                return NotFound(new { message = "Zasób lub użytkownik nie istnieje" });
            }

            resource.AssignedToUserId = userId;
            resource.IsAvailable = false;
            resource.LastModified = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Przypisano zasób {resourceId} do użytkownika {userId}");

            return Ok(new { message = "Zasób został przypisany" });
        }

        // POST: api/resources/5/release
        [HttpPost("{resourceId}/release")]
        public async Task<IActionResult> ReleaseResource(int resourceId)
        {
            _logger.LogInformation($"Zwalnianie zasobu {resourceId}");
            
            var resource = await _context.Resources.FindAsync(resourceId);

            if (resource == null)
            {
                return NotFound();
            }

            resource.AssignedToUserId = null;
            resource.IsAvailable = true;
            resource.LastModified = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Zwolniono zasób {resourceId}");

            return Ok(new { message = "Zasób został zwolniony" });
        }

        private async Task<bool> ResourceExists(int id)
        {
            return await _context.Resources.AnyAsync(e => e.Id == id);
        }
    }
}
