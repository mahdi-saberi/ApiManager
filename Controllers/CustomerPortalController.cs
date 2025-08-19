using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiManager.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "ApiAccess")] // Temporarily disabled for testing
    public class CustomerPortalController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<CustomerPortalController> _logger;

        public CustomerPortalController(ApiManagerContext context, ILogger<CustomerPortalController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerStats()
        {
            try
            {
                // For testing, use a default developer ID
                var developerId = 1; // This should be replaced with actual authentication later

                var today = DateTime.UtcNow.Date;
                var lastMonth = today.AddMonths(-1);
                var yesterday = today.AddDays(-1);

                // Get customer's active APIs
                var activeApis = await _context.ApiSubscriptions
                    .Where(s => s.DeveloperId == developerId && s.Status == "Active")
                    .CountAsync();

                // Get monthly requests
                var monthlyRequests = await _context.ApiUsages
                    .Where(u => u.DeveloperId == developerId && u.Timestamp >= lastMonth)
                    .CountAsync();

                var lastMonthRequests = await _context.ApiUsages
                    .Where(u => u.DeveloperId == developerId && u.Timestamp >= lastMonth.AddMonths(-1) && u.Timestamp < lastMonth)
                    .CountAsync();

                var requestGrowth = lastMonthRequests > 0 
                    ? ((double)(monthlyRequests - lastMonthRequests) / lastMonthRequests) * 100 
                    : 0;

                // Get monthly cost
                var monthlyCost = await _context.BillingRecords
                    .Where(b => b.DeveloperId == developerId && b.BillingDate >= lastMonth && b.Status == "Paid")
                    .SumAsync(b => b.TotalAmount);

                var lastMonthCost = await _context.BillingRecords
                    .Where(b => b.DeveloperId == developerId && b.BillingDate >= lastMonth.AddMonths(-1) && b.BillingDate < lastMonth && b.Status == "Paid")
                    .SumAsync(b => b.TotalAmount);

                var costReduction = lastMonthCost > 0 
                    ? ((double)(lastMonthCost - monthlyCost) / (double)lastMonthCost) * 100 
                    : 0;

                // Get active API keys
                var activeKeys = await _context.ApiKeys
                    .Where(k => k.DeveloperId == developerId && k.Status == "Active")
                    .CountAsync();

                var stats = new
                {
                    ActiveApis = activeApis,
                    MonthlyRequests = monthlyRequests,
                    RequestGrowth = Math.Round(requestGrowth, 1),
                    MonthlyCost = monthlyCost,
                    CostReduction = Math.Round(costReduction, 1),
                    ActiveKeys = activeKeys
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer statistics");
                return StatusCode(500, "خطا در دریافت آمار مشتری");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerApis()
        {
            try
            {
                // For testing, use a default developer ID
                var developerId = 1; // This should be replaced with actual authentication later

                var today = DateTime.UtcNow.Date;

                var customerApis = await _context.ApiSubscriptions
                    .Include(s => s.ApiDefinition)
                    .Where(s => s.DeveloperId == developerId)
                    .Select(s => new
                    {
                        Id = s.ApiDefinition.Id,
                        Name = s.ApiDefinition.Name,
                        Version = s.ApiDefinition.Version,
                        Status = s.Status,
                        Plan = s.Plan,
                        TodayRequests = _context.ApiUsages
                            .Count(u => u.ApiDefinitionId == s.ApiDefinitionId && 
                                      u.DeveloperId == developerId && 
                                      u.Timestamp.Date == today),
                        TodayCost = _context.ApiUsages
                            .Where(u => u.ApiDefinitionId == s.ApiDefinitionId && 
                                      u.DeveloperId == developerId && 
                                      u.Timestamp.Date == today)
                            .Sum(u => u.Cost ?? 0)
                    })
                    .ToListAsync();

                return Ok(customerApis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer APIs");
                return StatusCode(500, "خطا در دریافت API های مشتری");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerApiKeys()
        {
            try
            {
                // For testing, use a default developer ID
                var developerId = 1; // This should be replaced with actual authentication later

                var apiKeys = await _context.ApiKeys
                    .Where(k => k.DeveloperId == developerId)
                    .Select(k => new
                    {
                        Id = k.Id,
                        Name = k.Name,
                        Key = k.Key.Substring(0, Math.Min(20, k.Key.Length)) + "...",
                        FullKey = k.Key,
                        Status = k.Status,
                        Type = k.Type,
                        Scope = k.Scope,
                        CreatedAt = k.CreatedAt,
                        ExpiresAt = k.ExpiresAt,
                        DailyRequestLimit = k.DailyRequestLimit,
                        MonthlyRequestLimit = k.MonthlyRequestLimit
                    })
                    .ToListAsync();

                return Ok(apiKeys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer API keys");
                return StatusCode(500, "خطا در دریافت کلیدهای API مشتری");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerBilling()
        {
            try
            {
                // For testing, use a default developer ID
                var developerId = 1; // This should be replaced with actual authentication later

                var billing = await _context.BillingRecords
                    .Where(b => b.DeveloperId == developerId)
                    .OrderByDescending(b => b.BillingDate)
                    .Take(10)
                    .Select(b => new
                    {
                        InvoiceNumber = b.InvoiceNumber,
                        Amount = b.TotalAmount,
                        Status = b.Status,
                        BillingDate = b.BillingDate,
                        RequestCount = b.RequestCount
                    })
                    .ToListAsync();

                return Ok(billing);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer billing");
                return StatusCode(500, "خطا در دریافت صورتحساب مشتری");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDailyUsage()
        {
            try
            {
                // For testing, use a default developer ID
                var developerId = 1; // This should be replaced with actual authentication later

                var lastWeek = DateTime.UtcNow.AddDays(-7);
                var dailyUsage = await _context.ApiUsages
                    .Where(u => u.DeveloperId == developerId && u.Timestamp >= lastWeek)
                    .GroupBy(u => u.Timestamp.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        RequestCount = g.Count(),
                        Cost = g.Sum(u => u.Cost ?? 0)
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                return Ok(dailyUsage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting daily usage");
                return StatusCode(500, "خطا در دریافت استفاده روزانه");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyCosts()
        {
            try
            {
                // For testing, use a default developer ID
                var developerId = 1; // This should be replaced with actual authentication later

                var last6Months = DateTime.UtcNow.AddMonths(-6);
                var monthlyCosts = await _context.BillingRecords
                    .Where(b => b.DeveloperId == developerId)
                    .GroupBy(b => new { b.BillingDate.Year, b.BillingDate.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        MonthName = GetPersianMonthName(g.Key.Month),
                        Cost = g.Sum(b => b.TotalAmount)
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToListAsync();

                return Ok(monthlyCosts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly costs");
                return StatusCode(500, "خطا در دریافت هزینه‌های ماهانه");
            }
        }

        private string GetPersianMonthName(int month)
        {
            return month switch
            {
                1 => "فروردین",
                2 => "اردیبهشت",
                3 => "خرداد",
                4 => "تیر",
                5 => "مرداد",
                6 => "شهریور",
                7 => "مهر",
                8 => "آبان",
                9 => "آذر",
                10 => "دی",
                11 => "بهمن",
                12 => "اسفند",
                _ => "نامشخص"
            };
        }
    }
} 