using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "AdminOnly")] // Temporarily disabled for testing
    public class AnalyticsController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(ApiManagerContext context, ILogger<AnalyticsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAnalyticsData(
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
                return StatusCode(500, "خطا در دریافت داده‌های تحلیلی");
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

        [HttpGet]
        public async Task<IActionResult> GetTopApis(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int limit = 10)
        {
            try
            {
                var query = _context.ApiUsages.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(u => u.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(u => u.Timestamp <= endDate.Value);

                var topApis = await query
                    .Include(u => u.ApiDefinition)
                    .Where(u => u.ApiDefinitionId.HasValue)
                    .GroupBy(u => u.ApiDefinitionId)
                    .Select(g => new
                    {
                        ApiDefinitionId = g.Key,
                        ApiName = g.First().ApiDefinition.Name,
                        RequestCount = g.Count(),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                        SuccessRate = (double)g.Count(u => u.Status == "Success") / g.Count() * 100
                    })
                    .OrderByDescending(x => x.RequestCount)
                    .Take(limit)
                    .ToListAsync();

                return Ok(topApis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top APIs");
                return StatusCode(500, "خطا در دریافت برترین API ها");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTopDevelopers(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int limit = 10)
        {
            try
            {
                var query = _context.ApiUsages.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(u => u.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(u => u.Timestamp <= endDate.Value);

                var topDevelopers = await query
                    .Include(u => u.Developer)
                    .Where(u => u.DeveloperId.HasValue)
                    .GroupBy(u => u.DeveloperId)
                    .Select(g => new
                    {
                        DeveloperId = g.Key,
                        DeveloperName = g.First().Developer.CompanyName,
                        RequestCount = g.Count(),
                        TotalCost = g.Sum(u => u.Cost ?? 0),
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                        SuccessRate = (double)g.Count(u => u.Status == "Success") / g.Count() * 100
                    })
                    .OrderByDescending(x => x.RequestCount)
                    .Take(limit)
                    .ToListAsync();

                return Ok(topDevelopers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top developers");
                return StatusCode(500, "خطا در دریافت برترین توسعه‌دهندگان");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPerformanceMetrics(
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

                var metrics = await query
                    .GroupBy(u => u.ApiDefinitionId)
                    .Select(g => new
                    {
                        ApiDefinitionId = g.Key,
                        ApiName = g.First().ApiDefinition.Name,
                        TotalRequests = g.Count(),
                        SuccessfulRequests = g.Count(u => u.Status == "Success"),
                        FailedRequests = g.Count(u => u.Status != "Success"),
                        SuccessRate = (double)g.Count(u => u.Status == "Success") / g.Count() * 100,
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                        MinResponseTime = g.Min(u => u.ResponseTimeMs),
                        MaxResponseTime = g.Max(u => u.ResponseTimeMs),
                        TotalCost = g.Sum(u => u.Cost ?? 0)
                    })
                    .OrderByDescending(x => x.TotalRequests)
                    .ToListAsync();

                return Ok(metrics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving performance metrics");
                return StatusCode(500, "خطا در دریافت معیارهای عملکرد");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetErrorAnalysis(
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

                var errorAnalysis = await query
                    .Where(u => u.Status != "Success")
                    .GroupBy(u => u.Status)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count(),
                        Percentage = (double)g.Count() / query.Count() * 100,
                        AverageResponseTime = g.Average(u => u.ResponseTimeMs),
                        MostCommonApi = g.GroupBy(u => u.ApiDefinitionId)
                            .OrderByDescending(gg => gg.Count())
                            .Select(gg => gg.First().ApiDefinition.Name)
                            .FirstOrDefault()
                    })
                    .OrderByDescending(x => x.Count)
                    .ToListAsync();

                return Ok(errorAnalysis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving error analysis");
                return StatusCode(500, "خطا در دریافت تحلیل خطاها");
            }
        }
    }
} 