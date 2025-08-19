using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ApiManager.Controllers
{
    public class LogoutController : Controller
    {
        private readonly ILogger<LogoutController> _logger;

        public LogoutController(ILogger<LogoutController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                // In a real app, you'd clear authentication cookies and session
                _logger.LogInformation("User logout requested");

                // Clear any authentication cookies
                Response.Cookies.Delete("AuthToken");
                Response.Cookies.Delete("SessionId");

                // Redirect to home page
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            try
            {
                // In a real app, you'd clear authentication cookies and session
                _logger.LogInformation("User logout requested via POST");

                // Clear any authentication cookies
                Response.Cookies.Delete("AuthToken");
                Response.Cookies.Delete("SessionId");

                // Return success response
                return Ok(new { message = "خروج با موفقیت انجام شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, "خطا در خروج از سیستم");
            }
        }
    }
} 