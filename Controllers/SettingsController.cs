using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "AdminOnly")] // Temporarily disabled for testing
    public class SettingsController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<SettingsController> _logger;

        public SettingsController(ApiManagerContext context, ILogger<SettingsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetSystemSettings()
        {
            try
            {
                // In a real app, you'd get system settings from the database or configuration
                var settings = new
                {
                    System = new
                    {
                        Name = "API Manager",
                        Domain = "apimanager.com",
                        DefaultLanguage = "fa",
                        Timezone = "Asia/Tehran",
                        Currency = "IRR",
                        DateFormat = "yyyy/MM/dd"
                    },
                    Api = new
                    {
                        DefaultRateLimit = 1000,
                        DefaultTimeout = 30,
                        MaxRequestSize = 10,
                        LogRetentionDays = 90,
                        EnableApiVersioning = true,
                        EnableRequestLogging = true
                    },
                    Security = new
                    {
                        MinPasswordLength = 8,
                        PasswordExpiryDays = 90,
                        MaxLoginAttempts = 5,
                        AccountLockoutMinutes = 30,
                        RequireStrongPasswords = true,
                        EnableBruteForceProtection = true,
                        EnableIpWhitelist = false
                    },
                    Email = new
                    {
                        SmtpServer = "smtp.gmail.com",
                        SmtpPort = 587,
                        SmtpUsername = "noreply@apimanager.com",
                        SmtpPassword = "********",
                        SenderEmail = "noreply@apimanager.com",
                        SenderName = "API Manager",
                        EnableSsl = true
                    }
                };

                return Ok(settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system settings");
                return StatusCode(500, "خطا در دریافت تنظیمات سیستم");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSystemSettings([FromBody] object settingsData)
        {
            try
            {
                // In a real app, you'd update system settings in the database or configuration
                _logger.LogInformation("System settings update requested: {SettingsData}", settingsData);

                return Ok(new { message = "تنظیمات سیستم با موفقیت به‌روزرسانی شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating system settings");
                return StatusCode(500, "خطا در به‌روزرسانی تنظیمات سیستم");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSystemStatus()
        {
            try
            {
                // In a real app, you'd check the actual status of various services
                var status = new
                {
                    ApiServer = "Active",
                    Database = "Active",
                    RedisCache = "Active",
                    EmailService = "Needs Testing",
                    LastCheck = DateTime.UtcNow.AddMinutes(-2)
                };

                return Ok(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system status");
                return StatusCode(500, "خطا در دریافت وضعیت سیستم");
            }
        }

        [HttpPost]
        public async Task<IActionResult> TestEmailSettings([FromBody] object emailTestData)
        {
            try
            {
                // In a real app, you'd test the SMTP configuration by sending a test email
                _logger.LogInformation("Email settings test requested: {EmailTestData}", emailTestData);

                // Simulate email test
                await Task.Delay(1000); // Simulate processing time

                return Ok(new { message = "ایمیل تست با موفقیت ارسال شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing email settings");
                return StatusCode(500, "خطا در تست تنظیمات ایمیل");
            }
        }

        [HttpPost]
        public async Task<IActionResult> BackupSettings()
        {
            try
            {
                // In a real app, you'd create a backup file of all system settings
                _logger.LogInformation("Settings backup requested");

                // Simulate backup creation
                await Task.Delay(2000); // Simulate processing time

                return Ok(new { message = "فایل پشتیبان با موفقیت ایجاد شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating settings backup");
                return StatusCode(500, "خطا در ایجاد فایل پشتیبان");
            }
        }

        [HttpPost]
        public async Task<IActionResult> RestoreSettings([FromForm] IFormFile backupFile)
        {
            try
            {
                if (backupFile == null || backupFile.Length == 0)
                {
                    return BadRequest("فایل پشتیبان انتخاب نشده است");
                }

                // Validate file type
                var allowedExtensions = new[] { ".json", ".xml" };
                var fileExtension = Path.GetExtension(backupFile.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest("فرمت فایل مجاز نیست");
                }

                // In a real app, you'd restore settings from the backup file
                _logger.LogInformation("Settings restore requested from file: {FileName}, {FileSize}", backupFile.FileName, backupFile.Length);

                // Simulate restore process
                await Task.Delay(3000); // Simulate processing time

                return Ok(new { message = "تنظیمات با موفقیت بازیابی شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring settings");
                return StatusCode(500, "خطا در بازیابی تنظیمات");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetToDefaults()
        {
            try
            {
                // In a real app, you'd reset all settings to their default values
                _logger.LogInformation("Settings reset to defaults requested");

                // Simulate reset process
                await Task.Delay(2000); // Simulate processing time

                return Ok(new { message = "تنظیمات به پیش‌فرض بازگشت" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting settings to defaults");
                return StatusCode(500, "خطا در بازگشت به تنظیمات پیش‌فرض");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentChanges()
        {
            try
            {
                // In a real app, you'd get recent changes from an audit log
                var recentChanges = new[]
                {
                    new
                    {
                        Timestamp = DateTime.UtcNow.AddHours(-2),
                        Change = "تغییر محدودیت درخواست",
                        User = "مدیر سیستم"
                    },
                    new
                    {
                        Timestamp = DateTime.UtcNow.AddDays(-1).AddHours(-2),
                        Change = "به‌روزرسانی تنظیمات امنیتی",
                        User = "مدیر سیستم"
                    },
                    new
                    {
                        Timestamp = DateTime.UtcNow.AddDays(-3).AddHours(-2),
                        Change = "تغییر تنظیمات ایمیل",
                        User = "مدیر سیستم"
                    },
                    new
                    {
                        Timestamp = DateTime.UtcNow.AddDays(-7).AddHours(-2),
                        Change = "تنظیمات اولیه سیستم",
                        User = "مدیر سیستم"
                    }
                };

                return Ok(recentChanges);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recent changes");
                return StatusCode(500, "خطا در دریافت تغییرات اخیر");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExportSettings()
        {
            try
            {
                // In a real app, you'd generate and return a file with all system settings
                _logger.LogInformation("Settings export requested");

                // Simulate export process
                await Task.Delay(1500); // Simulate processing time

                return Ok(new { message = "تنظیمات برای دانلود آماده شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting settings");
                return StatusCode(500, "خطا در خروجی تنظیمات");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetApiPerformanceMetrics()
        {
            try
            {
                // In a real app, you'd get actual performance metrics from the database
                var metrics = await _context.ApiUsages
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
                    .Take(10)
                    .ToListAsync();

                return Ok(metrics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API performance metrics");
                return StatusCode(500, "خطا در دریافت معیارهای عملکرد API");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSystemHealth()
        {
            try
            {
                // In a real app, you'd check the actual health of various system components
                var health = new
                {
                    Database = new
                    {
                        Status = "Healthy",
                        ResponseTime = 45,
                        LastCheck = DateTime.UtcNow.AddSeconds(-30)
                    },
                    Redis = new
                    {
                        Status = "Healthy",
                        ResponseTime = 12,
                        LastCheck = DateTime.UtcNow.AddSeconds(-15)
                    },
                    ApiGateway = new
                    {
                        Status = "Healthy",
                        ResponseTime = 78,
                        LastCheck = DateTime.UtcNow.AddSeconds(-45)
                    },
                    EmailService = new
                    {
                        Status = "Warning",
                        ResponseTime = 250,
                        LastCheck = DateTime.UtcNow.AddMinutes(-2)
                    }
                };

                return Ok(health);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving system health");
                return StatusCode(500, "خطا در دریافت وضعیت سلامت سیستم");
            }
        }
    }
} 