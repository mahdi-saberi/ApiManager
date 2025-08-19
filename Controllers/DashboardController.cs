using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiManager.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "AdminOnly")] // Temporarily disabled for testing
    public class DashboardController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ApiManagerContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var today = DateTime.UtcNow.Date;
                var lastMonth = today.AddMonths(-1);
                var yesterday = today.AddDays(-1);

                // Get API statistics
                var totalApis = await _context.ApiDefinitions.CountAsync();
                var activeApis = await _context.ApiDefinitions.CountAsync(a => a.Status == "Published");

                // Get developer statistics
                var totalDevelopers = await _context.Developers.CountAsync();
                var activeDevelopers = await _context.Developers.CountAsync(d => d.Status == "Active");

                // Get today's requests
                var todayRequests = await _context.ApiUsages
                    .CountAsync(u => u.Timestamp.Date == today);

                var yesterdayRequests = await _context.ApiUsages
                    .CountAsync(u => u.Timestamp.Date == yesterday);

                var requestGrowth = yesterdayRequests > 0 
                    ? ((double)(todayRequests - yesterdayRequests) / yesterdayRequests) * 100 
                    : 0;

                // Get monthly revenue
                var monthlyRevenue = await _context.BillingRecords
                    .Where(b => b.BillingDate >= lastMonth && b.Status == "Paid")
                    .SumAsync(b => b.TotalAmount);

                var lastMonthRevenue = await _context.BillingRecords
                    .Where(b => b.BillingDate >= lastMonth.AddMonths(-1) && b.BillingDate < lastMonth && b.Status == "Paid")
                    .SumAsync(b => b.TotalAmount);

                var revenueGrowth = lastMonthRevenue > 0 
                    ? ((double)(monthlyRevenue - lastMonthRevenue) / (double)lastMonthRevenue) * 100 
                    : 0;

                // Get error statistics
                var todayErrors = await _context.ApiUsages
                    .CountAsync(u => u.Timestamp.Date == today && u.Status != "Success");

                var yesterdayErrors = await _context.ApiUsages
                    .CountAsync(u => u.Timestamp.Date == yesterday && u.Status != "Success");

                var errorReduction = yesterdayErrors > 0 
                    ? ((double)(yesterdayErrors - todayErrors) / yesterdayErrors) * 100 
                    : 0;

                // Get active API keys
                var activeApiKeys = await _context.ApiKeys
                    .CountAsync(k => k.Status == "Active");

                var lastMonthKeys = await _context.ApiKeys
                    .CountAsync(k => k.CreatedAt < lastMonth && k.Status == "Active");

                var keyGrowth = lastMonthKeys > 0 
                    ? ((double)(activeApiKeys - lastMonthKeys) / lastMonthKeys) * 100 
                    : 0;

                var stats = new
                {
                    TotalApis = totalApis,
                    ActiveApis = activeApis,
                    TotalDevelopers = totalDevelopers,
                    ActiveDevelopers = activeDevelopers,
                    TodayRequests = todayRequests,
                    YesterdayRequests = yesterdayRequests,
                    RequestGrowth = Math.Round(requestGrowth, 1),
                    MonthlyRevenue = monthlyRevenue,
                    RevenueGrowth = Math.Round(revenueGrowth, 1),
                    TodayErrors = todayErrors,
                    ErrorReduction = Math.Round(errorReduction, 1),
                    ActiveApiKeys = activeApiKeys,
                    KeyGrowth = Math.Round(keyGrowth, 1)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard statistics");
                return StatusCode(500, "خطا در دریافت آمار داشبورد");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentActivity()
        {
            try
            {
                var recentActivity = await _context.ApiUsages
                    .Include(u => u.Developer)
                    .Include(u => u.ApiDefinition)
                    .OrderByDescending(u => u.Timestamp)
                    .Take(10)
                    .Select(u => new
                    {
                        Action = $"درخواست {u.HttpMethod} به {(u.ApiDefinition != null ? u.ApiDefinition.Name : "API ناشناس")}",
                        User = u.Developer != null ? u.Developer.CompanyName : "کاربر ناشناس",
                        Time = u.Timestamp,
                        Status = u.Status
                    })
                    .ToListAsync();

                return Ok(recentActivity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent activity");
                return StatusCode(500, "خطا در دریافت فعالیت‌های اخیر");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTopApis()
        {
            try
            {
                var topApis = await _context.ApiUsages
                    .Include(u => u.ApiDefinition)
                    .Where(u => u.ApiDefinition != null)
                    .GroupBy(u => u.ApiDefinitionId)
                    .Select(g => new
                    {
                        ApiName = g.First().ApiDefinition != null ? g.First().ApiDefinition.Name : "API ناشناس",
                        RequestCount = g.Count(),
                        Revenue = g.Sum(u => u.Cost ?? 0),
                        ApiId = g.Key
                    })
                    .OrderByDescending(x => x.RequestCount)
                    .Take(10)
                    .ToListAsync();

                return Ok(topApis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top APIs");
                return StatusCode(500, "خطا در دریافت محبوب‌ترین API ها");
            }
        }
    }
} 