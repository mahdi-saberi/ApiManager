using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.AspNetCore.Authorization;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "AdminOnly")] // Temporarily disabled for testing
    public class DevelopersController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<DevelopersController> _logger;

        public DevelopersController(ApiManagerContext context, ILogger<DevelopersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Developers
        public async Task<IActionResult> Index(string search, string status)
        {
            try
            {
                var query = _context.Developers
                    .Include(d => d.ApiKeys)
                    .Include(d => d.Subscriptions)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                    query = query.Where(d => d.CompanyName.Contains(search) || d.ContactPerson.Contains(search) || d.Email.Contains(search));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(d => d.Status == status);

                var developers = await query
                    .OrderByDescending(d => d.CreatedAt)
                    .ToListAsync();

                return View(developers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving developers for Index view");
                return View(new List<Developer>());
            }
        }

        // GET: Developers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Developers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompanyName,ContactPerson,Email,Phone,Website,Address,Status")] Developer developer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    developer.CreatedAt = DateTime.UtcNow;
                    developer.UpdatedAt = DateTime.UtcNow;
                    developer.Status = developer.Status ?? "Pending";

                    _context.Add(developer);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Created new developer: {CompanyName}", developer.CompanyName);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating developer");
                    ModelState.AddModelError("", "خطا در ایجاد توسعه‌دهنده. لطفاً دوباره تلاش کنید.");
                }
            }
            return View(developer);
        }

        // GET: Developers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var developer = await _context.Developers
                .Include(d => d.ApiKeys)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null)
            {
                return NotFound();
            }

            return View(developer);
        }

        // POST: Developers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CompanyName,ContactPerson,Email,Phone,Website,Address,Status,CreatedAt")] Developer developer)
        {
            if (id != developer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    developer.UpdatedAt = DateTime.UtcNow;
                    _context.Update(developer);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Updated developer: {CompanyName}", developer.CompanyName);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DeveloperExists(developer.Id))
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
                    _logger.LogError(ex, "Error updating developer");
                    ModelState.AddModelError("", "خطا در بروزرسانی توسعه‌دهنده. لطفاً دوباره تلاش کنید.");
                }
            }
            return View(developer);
        }

        // GET: Developers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var developer = await _context.Developers
                .Include(d => d.ApiKeys)
                .Include(d => d.Subscriptions)
                    .ThenInclude(s => s.ApiDefinition)
                .Include(d => d.UsageLogs)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null)
            {
                return NotFound();
            }

            return View(developer);
        }

        // GET: Developers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var developer = await _context.Developers
                .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null)
            {
                return NotFound();
            }

            return View(developer);
        }

        // POST: Developers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var developer = await _context.Developers.FindAsync(id);
            if (developer != null)
            {
                _context.Developers.Remove(developer);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Deleted developer: {CompanyName}", developer.CompanyName);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DeveloperExists(int id)
        {
            return _context.Developers.Any(e => e.Id == id);
        }

        // API Endpoints for AJAX calls
        [HttpGet]
        [Route("api/[controller]")]
        public async Task<IActionResult> GetDevelopers(
            [FromQuery] string? status = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.Developers
                    .Include(d => d.ApiKeys)
                    .Include(d => d.Subscriptions)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(d => d.Status == status);

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(d => d.CompanyName.Contains(search) || d.ContactPerson.Contains(search) || d.Email.Contains(search));

                // Apply pagination
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var developers = await query
                    .OrderByDescending(d => d.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Total-Pages", totalPages.ToString());
                Response.Headers.Add("X-Current-Page", page.ToString());

                _logger.LogInformation("Retrieved {Count} developers", developers.Count);
                return Ok(developers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving developers");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Developers/5
        [HttpGet]
        [Route("api/[controller]/{id}")]
        public async Task<IActionResult> GetDeveloper(int id)
        {
            try
            {
                var developer = await _context.Developers
                    .Include(d => d.ApiKeys)
                    .Include(d => d.Subscriptions)
                        .ThenInclude(s => s.ApiDefinition)
                    .Include(d => d.UsageLogs)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (developer == null)
                {
                    _logger.LogWarning("Developer with ID {Id} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved developer with ID {Id}", id);
                return Ok(developer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving developer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Developers
        [HttpPost]
        [Route("api/[controller]")]
        public async Task<IActionResult> CreateDeveloper([FromBody] Developer developer)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                developer.CreatedAt = DateTime.UtcNow;
                developer.UpdatedAt = DateTime.UtcNow;

                _context.Developers.Add(developer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new developer: {CompanyName}", developer.CompanyName);
                return CreatedAtAction(nameof(GetDeveloper), new { id = developer.Id }, developer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating developer");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/Developers/5
        [HttpPut]
        [Route("api/[controller]/{id}")]
        public async Task<IActionResult> UpdateDeveloper(int id, [FromBody] Developer developer)
        {
            try
            {
                if (id != developer.Id)
                {
                    return BadRequest();
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingDeveloper = await _context.Developers.FindAsync(id);
                if (existingDeveloper == null)
                {
                    return NotFound();
                }

                existingDeveloper.CompanyName = developer.CompanyName;
                existingDeveloper.ContactPerson = developer.ContactPerson;
                existingDeveloper.Email = developer.Email;
                existingDeveloper.Phone = developer.Phone;
                existingDeveloper.Website = developer.Website;
                existingDeveloper.Address = developer.Address;
                existingDeveloper.Status = developer.Status;
                existingDeveloper.UpdatedAt = DateTime.UtcNow;

                _context.Update(existingDeveloper);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated developer: {CompanyName}", existingDeveloper.CompanyName);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating developer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/Developers/5
        [HttpDelete]
        [Route("api/[controller]/{id}")]
        public async Task<IActionResult> DeleteDeveloper(int id)
        {
            try
            {
                var developer = await _context.Developers.FindAsync(id);
                if (developer == null)
                {
                    return NotFound();
                }

                _context.Developers.Remove(developer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted developer: {CompanyName}", developer.CompanyName);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting developer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Developers/5/suspend
        [HttpPost]
        [Route("api/[controller]/{id}/suspend")]
        public async Task<IActionResult> SuspendDeveloper(int id)
        {
            try
            {
                var developer = await _context.Developers.FindAsync(id);
                if (developer == null)
                {
                    return NotFound();
                }

                developer.Status = "Suspended";
                developer.UpdatedAt = DateTime.UtcNow;

                _context.Update(developer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Suspended developer: {CompanyName}", developer.CompanyName);
                return Ok(new { message = "Developer successfully suspended" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error suspending developer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Developers/5/activate
        [HttpPost]
        [Route("api/[controller]/{id}/activate")]
        public async Task<IActionResult> ActivateDeveloper(int id)
        {
            try
            {
                var developer = await _context.Developers.FindAsync(id);
                if (developer == null)
                {
                    return NotFound();
                }

                developer.Status = "Active";
                developer.UpdatedAt = DateTime.UtcNow;

                _context.Update(developer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Activated developer: {CompanyName}", developer.CompanyName);
                return Ok(new { message = "Developer successfully activated" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating developer with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Developers/5/usage
        [HttpGet]
        [Route("api/[controller]/{id}/usage")]
        public async Task<IActionResult> GetDeveloperUsage(int id, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.UtcNow.AddDays(-30);
                var end = endDate ?? DateTime.UtcNow;

                var usage = await _context.ApiUsages
                    .Where(u => u.DeveloperId == id && u.Timestamp >= start && u.Timestamp <= end)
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
                _logger.LogError(ex, "Error retrieving developer usage for ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Developers/5/billing
        [HttpGet]
        [Route("api/[controller]/{id}/billing")]
        public async Task<IActionResult> GetDeveloperBilling(int id, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.UtcNow.AddDays(-30);
                var end = endDate ?? DateTime.UtcNow;

                var billing = await _context.BillingRecords
                    .Where(b => b.DeveloperId == id && b.BillingDate >= start && b.BillingDate <= end)
                    .GroupBy(b => b.BillingDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        InvoiceCount = g.Count(),
                        TotalAmount = g.Sum(b => b.TotalAmount),
                        PaidAmount = g.Sum(b => b.Status == "Paid" ? b.TotalAmount : 0),
                        PendingAmount = g.Sum(b => b.Status == "Pending" ? b.TotalAmount : 0)
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                return Ok(billing);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving developer billing for ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
} 