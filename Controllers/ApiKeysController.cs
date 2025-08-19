using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.AspNetCore.Authorization;

namespace ApiManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ApiAccess")]
    public class ApiKeysController : ControllerBase
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<ApiKeysController> _logger;

        public ApiKeysController(ApiManagerContext context, ILogger<ApiKeysController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/ApiKeys
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<ApiKey>>> GetApiKeys(
            [FromQuery] string? status = null,
            [FromQuery] string? type = null,
            [FromQuery] int? developerId = null,
            [FromQuery] int? apiDefinitionId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.ApiKeys
                    .Include(k => k.Developer)
                    .Include(k => k.ApiDefinition)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(k => k.Status == status);

                if (!string.IsNullOrEmpty(type))
                    query = query.Where(k => k.Type == type);

                if (developerId.HasValue)
                    query = query.Where(k => k.DeveloperId == developerId.Value);

                if (apiDefinitionId.HasValue)
                    query = query.Where(k => k.ApiDefinitionId == apiDefinitionId.Value);

                // Apply pagination
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var apiKeys = await query
                    .OrderByDescending(k => k.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Total-Pages", totalPages.ToString());
                Response.Headers.Add("X-Current-Page", page.ToString());

                _logger.LogInformation("Retrieved {Count} API keys", apiKeys.Count);
                return Ok(apiKeys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API keys");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiKeys/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiKey>> GetApiKey(int id)
        {
            try
            {
                var apiKey = await _context.ApiKeys
                    .Include(k => k.Developer)
                    .Include(k => k.ApiDefinition)
                    .Include(k => k.Permissions)
                    .Include(k => k.UsageLogs)
                    .FirstOrDefaultAsync(k => k.Id == id);

                if (apiKey == null)
                {
                    _logger.LogWarning("API key with ID {Id} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved API key with ID {Id}", id);
                return Ok(apiKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiKeys
        [HttpPost]
        public async Task<ActionResult<ApiKey>> CreateApiKey(ApiKey apiKey)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Generate a secure API key
                    apiKey.Key = GenerateSecureApiKey();
                    apiKey.CreatedAt = DateTime.UtcNow;
                    apiKey.Status = "Active";

                    _context.ApiKeys.Add(apiKey);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Created new API key with ID {Id}", apiKey.Id);
                    return CreatedAtAction(nameof(GetApiKey), new { id = apiKey.Id }, apiKey);
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating API key");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/ApiKeys/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApiKey(int id, ApiKey apiKey)
        {
            try
            {
                if (id != apiKey.Id)
                {
                    return BadRequest();
                }

                var existingApiKey = await _context.ApiKeys.FindAsync(id);
                if (existingApiKey == null)
                {
                    _logger.LogWarning("API key with ID {Id} not found for update", id);
                    return NotFound();
                }

                // Update fields
                existingApiKey.Name = apiKey.Name;
                existingApiKey.Description = apiKey.Description;
                existingApiKey.Status = apiKey.Status;
                existingApiKey.Type = apiKey.Type;
                existingApiKey.Scope = apiKey.Scope;
                existingApiKey.ExpiresAt = apiKey.ExpiresAt;
                existingApiKey.DailyRequestLimit = apiKey.DailyRequestLimit;
                existingApiKey.MonthlyRequestLimit = apiKey.MonthlyRequestLimit;
                existingApiKey.RateLimitPerMinute = apiKey.RateLimitPerMinute;
                existingApiKey.RateLimitPerHour = apiKey.RateLimitPerHour;
                existingApiKey.AllowedIps = apiKey.AllowedIps;
                existingApiKey.BlockedIps = apiKey.BlockedIps;
                existingApiKey.AllowedReferrers = apiKey.AllowedReferrers;
                existingApiKey.BlockedReferrers = apiKey.BlockedReferrers;
                existingApiKey.AllowedUserAgents = apiKey.AllowedUserAgents;
                existingApiKey.BlockedUserAgents = apiKey.BlockedUserAgents;
                existingApiKey.GrantedPermissions = apiKey.GrantedPermissions;
                existingApiKey.DeniedPermissions = apiKey.DeniedPermissions;
                existingApiKey.Metadata = apiKey.Metadata;
                existingApiKey.IsTestKey = apiKey.IsTestKey;
                existingApiKey.Environment = apiKey.Environment;

                _context.Entry(existingApiKey).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApiKeyExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                _logger.LogInformation("Updated API key with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/ApiKeys/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApiKey(int id)
        {
            try
            {
                var apiKey = await _context.ApiKeys.FindAsync(id);
                if (apiKey == null)
                {
                    _logger.LogWarning("API key with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                _context.ApiKeys.Remove(apiKey);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted API key with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiKeys/5/revoke
        [HttpPost("{id}/revoke")]
        public async Task<IActionResult> RevokeApiKey(int id, [FromBody] string reason)
        {
            try
            {
                var apiKey = await _context.ApiKeys.FindAsync(id);
                if (apiKey == null)
                {
                    return NotFound();
                }

                if (apiKey.Status == "Revoked")
                {
                    return BadRequest("API key is already revoked");
                }

                apiKey.Status = "Revoked";
                apiKey.RevokedAt = DateTime.UtcNow;
                apiKey.RevocationReason = reason;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Revoked API key with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiKeys/5/regenerate
        [HttpPost("{id}/regenerate")]
        public async Task<IActionResult> RegenerateApiKey(int id)
        {
            try
            {
                var apiKey = await _context.ApiKeys.FindAsync(id);
                if (apiKey == null)
                {
                    return NotFound();
                }

                // Generate new key
                apiKey.Key = GenerateSecureApiKey();

                await _context.SaveChangesAsync();

                _logger.LogInformation("Regenerated API key with ID {Id}", id);
                return Ok(new { newKey = apiKey.Key });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error regenerating API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiKeys/5/usage
        [HttpGet("{id}/usage")]
        public async Task<ActionResult<object>> GetApiKeyUsage(int id, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var query = _context.ApiUsages.Where(u => u.ApiKeyId == id);

                if (startDate.HasValue)
                    query = query.Where(u => u.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(u => u.Timestamp <= endDate.Value);

                var usage = await query
                    .GroupBy(u => u.Status)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count(),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs)
                    })
                    .ToListAsync();

                var totalRequests = await query.CountAsync();
                var totalCost = await query.SumAsync(u => u.Cost ?? 0);
                var successfulRequests = await query.CountAsync(u => u.Status == "Success");
                var failedRequests = await query.CountAsync(u => u.Status != "Success");

                var result = new
                {
                    TotalRequests = totalRequests,
                    SuccessfulRequests = successfulRequests,
                    FailedRequests = failedRequests,
                    TotalCost = totalCost,
                    SuccessRate = totalRequests > 0 ? (double)successfulRequests / totalRequests * 100 : 0,
                    Breakdown = usage
                };

                _logger.LogInformation("Retrieved usage statistics for API key with ID {Id}", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving usage statistics for API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/ApiKeys/5/permissions
        [HttpPost("{id}/permissions")]
        public async Task<IActionResult> UpdateApiKeyPermissions(int id, [FromBody] List<ApiKeyPermission> permissions)
        {
            try
            {
                var apiKey = await _context.ApiKeys
                    .Include(k => k.Permissions)
                    .FirstOrDefaultAsync(k => k.Id == id);

                if (apiKey == null)
                {
                    return NotFound();
                }

                // Remove existing permissions
                _context.ApiKeyPermissions.RemoveRange(apiKey.Permissions);

                // Add new permissions
                foreach (var permission in permissions)
                {
                    permission.ApiKeyId = id;
                    permission.CreatedAt = DateTime.UtcNow;
                    _context.ApiKeyPermissions.Add(permission);
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated permissions for API key with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating permissions for API key with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        private string GenerateSecureApiKey()
        {
            return "key_" + Guid.NewGuid().ToString("N") + "_" + DateTime.UtcNow.Ticks.ToString("x");
        }

        private bool ApiKeyExists(int id)
        {
            return _context.ApiKeys.Any(e => e.Id == id);
        }
    }
} 