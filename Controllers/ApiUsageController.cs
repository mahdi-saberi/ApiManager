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
    public class ApiUsageController : ControllerBase
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<ApiUsageController> _logger;

        public ApiUsageController(ApiManagerContext context, ILogger<ApiUsageController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/ApiUsage
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<ApiUsage>>> GetApiUsage(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string? status = null,
            [FromQuery] int? developerId = null,
            [FromQuery] int? apiDefinitionId = null,
            [FromQuery] int? apiEndpointId = null,
            [FromQuery] int? apiKeyId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100)
        {
            try
            {
                var query = _context.ApiUsages
                    .Include(u => u.ApiDefinition)
                    .Include(u => u.ApiEndpoint)
                    .Include(u => u.Developer)
                    .Include(u => u.ApiKey)
                    .AsQueryable();

                // Apply filters
                if (startDate.HasValue)
                    query = query.Where(u => u.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(u => u.Timestamp <= endDate.Value);

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(u => u.Status == status);

                if (developerId.HasValue)
                    query = query.Where(u => u.DeveloperId == developerId.Value);

                if (apiDefinitionId.HasValue)
                    query = query.Where(u => u.ApiDefinitionId == apiDefinitionId.Value);

                if (apiEndpointId.HasValue)
                    query = query.Where(u => u.ApiEndpointId == apiEndpointId.Value);

                if (apiKeyId.HasValue)
                    query = query.Where(u => u.ApiKeyId == apiKeyId.Value);

                // Apply pagination
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var usage = await query
                    .OrderByDescending(u => u.Timestamp)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Total-Pages", totalPages.ToString());
                Response.Headers.Add("X-Current-Page", page.ToString());

                _logger.LogInformation("Retrieved {Count} API usage records", usage.Count);
                return Ok(usage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API usage");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiUsage/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiUsage>> GetApiUsage(int id)
        {
            try
            {
                var apiUsage = await _context.ApiUsages
                    .Include(u => u.ApiDefinition)
                    .Include(u => u.ApiEndpoint)
                    .Include(u => u.Developer)
                    .Include(u => u.ApiKey)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (apiUsage == null)
                {
                    _logger.LogWarning("API usage with ID {Id} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved API usage with ID {Id}", id);
                return Ok(apiUsage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API usage with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiUsage/dashboard
        [HttpGet("dashboard")]
        public async Task<ActionResult<object>> GetDashboardData(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var query = _context.ApiUsages.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(u => u.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(u => u.Timestamp <= endDate.Value);

                // Overall statistics
                var totalRequests = await query.CountAsync();
                var successfulRequests = await query.CountAsync(u => u.Status == "Success");
                var failedRequests = await query.CountAsync(u => u.Status != "Success");
                var totalCost = await query.SumAsync(u => u.Cost ?? 0);
                var averageResponseTime = await query.AverageAsync(u => u.ResponseTimeMs);

                // Status breakdown
                var statusBreakdown = await query
                    .GroupBy(u => u.Status)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count(),
                        Percentage = (double)g.Count() / totalRequests * 100
                    })
                    .ToListAsync();

                // HTTP status code breakdown
                var statusCodeBreakdown = await query
                    .GroupBy(u => u.HttpStatusCode)
                    .Select(g => new
                    {
                        StatusCode = g.Key,
                        Count = g.Count(),
                        Percentage = (double)g.Count() / totalRequests * 100
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync();

                // Top APIs by usage
                var topApis = await query
                    .Where(u => u.ApiDefinitionId.HasValue)
                    .GroupBy(u => u.ApiDefinitionId)
                    .Select(g => new
                    {
                        ApiDefinitionId = g.Key,
                        Count = g.Count(),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs)
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync();

                // Top developers by usage
                var topDevelopers = await query
                    .Where(u => u.DeveloperId.HasValue)
                    .GroupBy(u => u.DeveloperId)
                    .Select(g => new
                    {
                        DeveloperId = g.Key,
                        Count = g.Count(),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs)
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync();

                // Hourly usage pattern
                var hourlyUsage = await query
                    .GroupBy(u => u.Timestamp.Hour)
                    .Select(g => new
                    {
                        Hour = g.Key,
                        Count = g.Count(),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs)
                    })
                    .OrderBy(x => x.Hour)
                    .ToListAsync();

                // Daily usage pattern
                var dailyUsage = await query
                    .GroupBy(u => u.Timestamp.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.Count(),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs)
                    })
                    .OrderByDescending(x => x.Date)
                    .Take(30)
                    .ToListAsync();

                var result = new
                {
                    Summary = new
                    {
                        TotalRequests = totalRequests,
                        SuccessfulRequests = successfulRequests,
                        FailedRequests = failedRequests,
                        SuccessRate = totalRequests > 0 ? (double)successfulRequests / totalRequests * 100 : 0,
                        TotalCost = totalCost,
                        AverageResponseTime = averageResponseTime
                    },
                    StatusBreakdown = statusBreakdown,
                    StatusCodeBreakdown = statusCodeBreakdown,
                    TopApis = topApis,
                    TopDevelopers = topDevelopers,
                    HourlyUsage = hourlyUsage,
                    DailyUsage = dailyUsage
                };

                _logger.LogInformation("Retrieved dashboard data");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving dashboard data");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/ApiUsage/analytics
        [HttpGet("analytics")]
        public async Task<ActionResult<object>> GetAnalytics(
            [FromQuery] string groupBy = "day",
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int? apiDefinitionId = null,
            [FromQuery] int? developerId = null)
        {
            try
            {
                var query = _context.ApiUsages.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(u => u.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(u => u.Timestamp <= endDate.Value);

                if (apiDefinitionId.HasValue)
                    query = query.Where(u => u.ApiDefinitionId == apiDefinitionId.Value);

                if (developerId.HasValue)
                    query = query.Where(u => u.DeveloperId == developerId.Value);

                object analytics;

                switch (groupBy.ToLower())
                {
                    case "hour":
                        analytics = await GetHourlyAnalytics(query);
                        break;
                    case "day":
                        analytics = await GetDailyAnalytics(query);
                        break;
                    case "week":
                        analytics = await GetWeeklyAnalytics(query);
                        break;
                    case "month":
                        analytics = await GetMonthlyAnalytics(query);
                        break;
                    default:
                        analytics = await GetDailyAnalytics(query);
                        break;
                }

                _logger.LogInformation("Retrieved analytics data grouped by {GroupBy}", groupBy);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving analytics data");
                return StatusCode(500, "Internal server error");
            }
        }

        private async Task<object> GetHourlyAnalytics(IQueryable<ApiUsage> query)
        {
            return await query
                .GroupBy(u => new { u.Timestamp.Date, u.Timestamp.Hour })
                .Select(g => new
                {
                    Date = g.Key.Date,
                    Hour = g.Key.Hour,
                    Count = g.Count(),
                    SuccessfulCount = g.Count(u => u.Status == "Success"),
                    FailedCount = g.Count(u => u.Status != "Success"),
                    TotalCost = g.Sum(u => u.Cost ?? 0),
                    AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                    MinResponseTime = g.Min(u => u.ResponseTimeMs),
                    MaxResponseTime = g.Max(u => u.ResponseTimeMs)
                })
                .OrderBy(x => x.Date)
                .ThenBy(x => x.Hour)
                .ToListAsync();
        }

        private async Task<object> GetDailyAnalytics(IQueryable<ApiUsage> query)
        {
            return await query
                .GroupBy(u => u.Timestamp.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count(),
                    SuccessfulCount = g.Count(u => u.Status == "Success"),
                    FailedCount = g.Count(u => u.Status != "Success"),
                    TotalCost = g.Sum(u => u.Cost ?? 0),
                    AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                    MinResponseTime = g.Min(u => u.ResponseTimeMs),
                    MaxResponseTime = g.Max(u => u.ResponseTimeMs)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();
        }

        private async Task<object> GetWeeklyAnalytics(IQueryable<ApiUsage> query)
        {
            return await query
                .GroupBy(u => new { Year = u.Timestamp.Year, Week = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(u.Timestamp, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday) })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Week = g.Key.Week,
                    Count = g.Count(),
                    SuccessfulCount = g.Count(u => u.Status == "Success"),
                    FailedCount = g.Count(u => u.Status != "Success"),
                    TotalCost = g.Sum(u => u.Cost ?? 0),
                    AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                    MinResponseTime = g.Min(u => u.ResponseTimeMs),
                    MaxResponseTime = g.Max(u => u.ResponseTimeMs)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Week)
                .ToListAsync();
        }

        private async Task<object> GetMonthlyAnalytics(IQueryable<ApiUsage> query)
        {
            return await query
                .GroupBy(u => new { u.Timestamp.Year, u.Timestamp.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count(),
                    SuccessfulCount = g.Count(u => u.Status == "Success"),
                    FailedCount = g.Count(u => u.Status != "Success"),
                    TotalCost = g.Sum(u => u.Cost ?? 0),
                    AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                    MinResponseTime = g.Min(u => u.ResponseTimeMs),
                    MaxResponseTime = g.Max(u => u.ResponseTimeMs)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();
        }

        // POST: api/ApiUsage
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ApiUsage>> CreateApiUsage(ApiUsage apiUsage)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    apiUsage.Timestamp = DateTime.UtcNow;
                    apiUsage.RequestId = Guid.NewGuid().ToString();
                    apiUsage.CorrelationId = Guid.NewGuid().ToString();

                    _context.ApiUsages.Add(apiUsage);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Created new API usage record with ID {Id}", apiUsage.Id);
                    return CreatedAtAction(nameof(GetApiUsage), new { id = apiUsage.Id }, apiUsage);
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating API usage record");
                return StatusCode(500, "Internal server error");
            }
        }
    }
} 