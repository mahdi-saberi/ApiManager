using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "ApiAccess")] // Temporarily disabled for testing
    public class ApiDefinitionsController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<ApiDefinitionsController> _logger;

        public ApiDefinitionsController(ApiManagerContext context, ILogger<ApiDefinitionsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: ApiDefinitions
        public async Task<IActionResult> Index(string search, string status, string protocol, string environment)
        {
            try
            {
                var query = _context.ApiDefinitions
                    .Include(a => a.Endpoints)
                    .Include(a => a.Subscriptions)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                    query = query.Where(a => a.Name.Contains(search) || a.Description.Contains(search));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(a => a.Status == status);

                if (!string.IsNullOrEmpty(protocol))
                    query = query.Where(a => a.Protocol == protocol);

                if (!string.IsNullOrEmpty(environment))
                    query = query.Where(a => a.Environment == environment);

                var apiDefinitions = await query
                    .OrderByDescending(a => a.CreatedAt)
                    .ToListAsync();

                return View(apiDefinitions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API definitions for Index view");
                return View(new List<ApiDefinition>());
            }
        }

        // GET: ApiDefinitions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ApiDefinitions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Version,Protocol,Environment,BaseUrl,Status")] ApiDefinition apiDefinition)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    apiDefinition.CreatedAt = DateTime.UtcNow;
                    apiDefinition.UpdatedAt = DateTime.UtcNow;
                    apiDefinition.Status = apiDefinition.Status ?? "Draft";

                    _context.Add(apiDefinition);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Created new API definition: {Name}", apiDefinition.Name);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating API definition");
                    ModelState.AddModelError("", "خطا در ایجاد API. لطفاً دوباره تلاش کنید.");
                }
            }
            return View(apiDefinition);
        }

        // GET: ApiDefinitions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var apiDefinition = await _context.ApiDefinitions
                .Include(a => a.Endpoints)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (apiDefinition == null)
            {
                return NotFound();
            }

            return View(apiDefinition);
        }

        // POST: ApiDefinitions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Version,Protocol,Environment,BaseUrl,Status,CreatedAt")] ApiDefinition apiDefinition)
        {
            if (id != apiDefinition.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    apiDefinition.UpdatedAt = DateTime.UtcNow;
                    _context.Update(apiDefinition);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Updated API definition: {Name}", apiDefinition.Name);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApiDefinitionExists(apiDefinition.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating API definition");
                    ModelState.AddModelError("", "خطا در بروزرسانی API. لطفاً دوباره تلاش کنید.");
                }
            }
            return View(apiDefinition);
        }

        // GET: ApiDefinitions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var apiDefinition = await _context.ApiDefinitions
                .Include(a => a.Endpoints)
                    .ThenInclude(e => e.Parameters)
                .Include(a => a.Endpoints)
                    .ThenInclude(e => e.Responses)
                .Include(a => a.Subscriptions)
                .Include(a => a.UsageLogs)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (apiDefinition == null)
            {
                return NotFound();
            }

            return View(apiDefinition);
        }

        // GET: ApiDefinitions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var apiDefinition = await _context.ApiDefinitions
                .FirstOrDefaultAsync(a => a.Id == id);

            if (apiDefinition == null)
            {
                return NotFound();
            }

            return View(apiDefinition);
        }

        // POST: ApiDefinitions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var apiDefinition = await _context.ApiDefinitions.FindAsync(id);
            if (apiDefinition != null)
            {
                _context.ApiDefinitions.Remove(apiDefinition);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Deleted API definition: {Name}", apiDefinition.Name);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ApiDefinitionExists(int id)
        {
            return _context.ApiDefinitions.Any(e => e.Id == id);
        }

        // API Endpoints for AJAX calls
        [HttpGet]
        [Route("api/[controller]")]
        public async Task<IActionResult> GetApiDefinitions(
            [FromQuery] string? status = null,
            [FromQuery] string? protocol = null,
            [FromQuery] string? environment = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.ApiDefinitions
                    .Include(a => a.Endpoints)
                    .Include(a => a.Subscriptions)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(a => a.Status == status);

                if (!string.IsNullOrEmpty(protocol))
                    query = query.Where(a => a.Protocol == protocol);

                if (!string.IsNullOrEmpty(environment))
                    query = query.Where(a => a.Environment == environment);

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(a => a.Name.Contains(search) || a.Description.Contains(search));

                // Apply pagination
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var apiDefinitions = await query
                    .OrderByDescending(a => a.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Total-Pages", totalPages.ToString());
                Response.Headers.Add("X-Current-Page", page.ToString());

                _logger.LogInformation("Retrieved {Count} API definitions", apiDefinitions.Count);
                return Ok(apiDefinitions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API definitions");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiDefinitions/5
        [HttpGet]
        [Route("api/[controller]/{id}")]
        public async Task<IActionResult> GetApiDefinition(int id)
        {
            try
            {
                var apiDefinition = await _context.ApiDefinitions
                    .Include(a => a.Endpoints)
                        .ThenInclude(e => e.Parameters)
                    .Include(a => a.Endpoints)
                        .ThenInclude(e => e.Responses)
                    .Include(a => a.Subscriptions)
                    .Include(a => a.UsageLogs)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (apiDefinition == null)
                {
                    _logger.LogWarning("API definition with ID {Id} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved API definition with ID {Id}", id);
                return Ok(apiDefinition);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API definition with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiDefinitions
        [HttpPost]
        [Route("api/[controller]")]
        public async Task<IActionResult> CreateApiDefinition([FromBody] ApiDefinition apiDefinition)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                apiDefinition.CreatedAt = DateTime.UtcNow;
                apiDefinition.UpdatedAt = DateTime.UtcNow;

                _context.ApiDefinitions.Add(apiDefinition);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new API definition: {Name}", apiDefinition.Name);
                return CreatedAtAction(nameof(GetApiDefinition), new { id = apiDefinition.Id }, apiDefinition);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating API definition");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/ApiDefinitions/5
        [HttpPut]
        [Route("api/[controller]/{id}")]
        public async Task<IActionResult> UpdateApiDefinition(int id, [FromBody] ApiDefinition apiDefinition)
        {
            try
            {
                if (id != apiDefinition.Id)
                {
                    return BadRequest();
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingApi = await _context.ApiDefinitions.FindAsync(id);
                if (existingApi == null)
                {
                    return NotFound();
                }

                existingApi.Name = apiDefinition.Name;
                existingApi.Description = apiDefinition.Description;
                existingApi.Version = apiDefinition.Version;
                existingApi.Protocol = apiDefinition.Protocol;
                existingApi.Environment = apiDefinition.Environment;
                existingApi.BaseUrl = apiDefinition.BaseUrl;
                existingApi.Status = apiDefinition.Status;
                existingApi.UpdatedAt = DateTime.UtcNow;

                _context.Update(existingApi);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated API definition: {Name}", existingApi.Name);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating API definition with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/ApiDefinitions/5
        [HttpDelete]
        [Route("api/[controller]/{id}")]
        public async Task<IActionResult> DeleteApiDefinition(int id)
        {
            try
            {
                var apiDefinition = await _context.ApiDefinitions.FindAsync(id);
                if (apiDefinition == null)
                {
                    return NotFound();
                }

                _context.ApiDefinitions.Remove(apiDefinition);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted API definition: {Name}", apiDefinition.Name);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting API definition with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiDefinitions/5/publish
        [HttpPost]
        [Route("api/[controller]/{id}/publish")]
        public async Task<IActionResult> PublishApiDefinition(int id)
        {
            try
            {
                var apiDefinition = await _context.ApiDefinitions.FindAsync(id);
                if (apiDefinition == null)
                {
                    return NotFound();
                }

                apiDefinition.Status = "Published";
                apiDefinition.UpdatedAt = DateTime.UtcNow;

                _context.Update(apiDefinition);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Published API definition: {Name}", apiDefinition.Name);
                return Ok(new { message = "API successfully published" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing API definition with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiDefinitions/5/deprecate
        [HttpPost]
        [Route("api/[controller]/{id}/deprecate")]
        public async Task<IActionResult> DeprecateApiDefinition(int id)
        {
            try
            {
                var apiDefinition = await _context.ApiDefinitions.FindAsync(id);
                if (apiDefinition == null)
                {
                    return NotFound();
                }

                apiDefinition.Status = "Deprecated";
                apiDefinition.UpdatedAt = DateTime.UtcNow;

                _context.Update(apiDefinition);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deprecated API definition: {Name}", apiDefinition.Name);
                return Ok(new { message = "API successfully deprecated" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deprecating API definition with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiDefinitions/5/usage
        [HttpGet]
        [Route("api/[controller]/{id}/usage")]
        public async Task<IActionResult> GetApiUsage(int id, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.UtcNow.AddDays(-30);
                var end = endDate ?? DateTime.UtcNow;

                var usage = await _context.ApiUsages
                    .Where(u => u.ApiDefinitionId == id && u.Timestamp >= start && u.Timestamp <= end)
                    .GroupBy(u => u.Timestamp.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        RequestCount = g.Count(),
                        SuccessCount = g.Count(u => u.Status == "Success"),
                        ErrorCount = g.Count(u => u.Status != "Success"),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs)
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                return Ok(usage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API usage for ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
} 