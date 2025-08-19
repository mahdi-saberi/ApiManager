using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Controllers
{
    // [Authorize] // Temporarily disabled for testing
    public class ProfileController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(ApiManagerContext context, ILogger<ProfileController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                // In a real app, you'd get the current user's ID from the authentication context
                // For now, we'll return a sample profile
                var profile = new
                {
                    FirstName = "مدیر",
                    LastName = "سیستم",
                    Email = "admin@apimanager.com",
                    Phone = "09123456789",
                    Position = "مدیر سیستم",
                    Company = "API Manager",
                    Address = "تهران، خیابان ولیعصر",
                    Bio = "مدیر سیستم API Manager با تجربه 5 سال در زمینه توسعه و مدیریت API",
                    ProfilePicture = "https://via.placeholder.com/150x150/2563eb/ffffff?text=MS",
                    LastLogin = DateTime.UtcNow.AddHours(-2),
                    LoginCountThisMonth = 45,
                    LastPasswordChange = DateTime.UtcNow.AddDays(-14),
                    AccountStatus = "Active"
                };

                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving profile");
                return StatusCode(500, "خطا در دریافت پروفایل");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] object profileData)
        {
            try
            {
                // In a real app, you'd update the user's profile in the database
                // For now, we'll just log the request
                _logger.LogInformation("Profile update requested: {ProfileData}", profileData);

                return Ok(new { message = "پروفایل با موفقیت به‌روزرسانی شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                return StatusCode(500, "خطا در به‌روزرسانی پروفایل");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromBody] object passwordData)
        {
            try
            {
                // In a real app, you'd validate the current password and update to the new one
                // For now, we'll just log the request
                _logger.LogInformation("Password change requested");

                return Ok(new { message = "رمز عبور با موفقیت تغییر یافت" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                return StatusCode(500, "خطا در تغییر رمز عبور");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfilePicture([FromForm] IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("فایل انتخاب نشده است");
                }

                // Validate file type
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType.ToLower()))
                {
                    return BadRequest("فرمت فایل مجاز نیست");
                }

                // Validate file size (5MB)
                if (file.Length > 5 * 1024 * 1024)
                {
                    return BadRequest("حجم فایل نباید بیشتر از 5MB باشد");
                }

                // In a real app, you'd save the file to storage and update the database
                // For now, we'll just log the request
                _logger.LogInformation("Profile picture update requested: {FileName}, {FileSize}", file.FileName, file.Length);

                return Ok(new { message = "تصویر پروفایل با موفقیت آپلود شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile picture");
                return StatusCode(500, "خطا در آپلود تصویر پروفایل");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSecuritySettings()
        {
            try
            {
                // In a real app, you'd get the current user's security settings
                var securitySettings = new
                {
                    TwoFactorAuth = true,
                    LoginNotifications = true,
                    SessionTimeout = false,
                    IpRestriction = false
                };

                return Ok(securitySettings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving security settings");
                return StatusCode(500, "خطا در دریافت تنظیمات امنیتی");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSecuritySettings([FromBody] object securityData)
        {
            try
            {
                // In a real app, you'd update the user's security settings
                _logger.LogInformation("Security settings update requested: {SecurityData}", securityData);

                return Ok(new { message = "تنظیمات امنیتی با موفقیت به‌روزرسانی شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating security settings");
                return StatusCode(500, "خطا در به‌روزرسانی تنظیمات امنیتی");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetNotificationPreferences()
        {
            try
            {
                // In a real app, you'd get the current user's notification preferences
                var notificationPreferences = new
                {
                    EmailNotifications = true,
                    SmsNotifications = false,
                    ApiAlerts = true,
                    BillingNotifications = true
                };

                return Ok(notificationPreferences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notification preferences");
                return StatusCode(500, "خطا در دریافت تنظیمات اطلاع‌رسانی");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateNotificationPreferences([FromBody] object notificationData)
        {
            try
            {
                // In a real app, you'd update the user's notification preferences
                _logger.LogInformation("Notification preferences update requested: {NotificationData}", notificationData);

                return Ok(new { message = "تنظیمات اطلاع‌رسانی با موفقیت به‌روزرسانی شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating notification preferences");
                return StatusCode(500, "خطا در به‌روزرسانی تنظیمات اطلاع‌رسانی");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAccountStatistics()
        {
            try
            {
                // In a real app, you'd get the current user's account statistics
                var statistics = new
                {
                    LastLogin = DateTime.UtcNow.AddHours(-2),
                    LoginCountThisMonth = 45,
                    LastPasswordChange = DateTime.UtcNow.AddDays(-14),
                    AccountStatus = "Active",
                    ProfilePicture = "https://via.placeholder.com/150x150/2563eb/ffffff?text=MS"
                };

                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving account statistics");
                return StatusCode(500, "خطا در دریافت آمار حساب کاربری");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExportProfileData()
        {
            try
            {
                // In a real app, you'd generate and return a file with the user's profile data
                _logger.LogInformation("Profile data export requested");

                return Ok(new { message = "اطلاعات پروفایل برای دانلود آماده شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting profile data");
                return StatusCode(500, "خطا در خروجی اطلاعات پروفایل");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeactivateAccount()
        {
            try
            {
                // In a real app, you'd deactivate the user's account
                _logger.LogInformation("Account deactivation requested");

                return Ok(new { message = "حساب کاربری با موفقیت غیرفعال شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating account");
                return StatusCode(500, "خطا در غیرفعال‌سازی حساب کاربری");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccount()
        {
            try
            {
                // In a real app, you'd delete the user's account
                _logger.LogInformation("Account deletion requested");

                return Ok(new { message = "حساب کاربری با موفقیت حذف شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account");
                return StatusCode(500, "خطا در حذف حساب کاربری");
            }
        }
    }
} 