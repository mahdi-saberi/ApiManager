using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;

        public AuthController(ApiManagerContext context, ILogger<AuthController> logger, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<ActionResult<object>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest("Email and password are required");
                }

                // In a real application, you would hash the password and verify against stored hash
                // For demo purposes, we'll use a simple check
                var developer = await _context.Developers
                    .FirstOrDefaultAsync(d => d.Email == request.Email);

                if (developer == null)
                {
                    _logger.LogWarning("Login attempt with non-existent email: {Email}", request.Email);
                    return Unauthorized("Invalid credentials");
                }

                if (developer.Status != "Active")
                {
                    _logger.LogWarning("Login attempt for inactive developer: {Email}", request.Email);
                    return Unauthorized("Account is not active");
                }

                // Simple password check (in production, use proper password hashing)
                if (request.Password != "demo123") // This should be replaced with proper authentication
                {
                    // Update failed login attempts
                    developer.FailedLoginAttempts++;
                    developer.UpdatedAt = DateTime.UtcNow;

                    // Check if account should be locked
                    if (developer.FailedLoginAttempts >= 5)
                    {
                        developer.Status = "Suspended";
                        developer.HasApiAccess = false;
                        developer.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                        _logger.LogWarning("Developer account locked due to multiple failed login attempts: {Email}", request.Email);
                    }

                    await _context.SaveChangesAsync();
                    return Unauthorized("Invalid credentials");
                }

                // Reset failed login attempts on successful login
                developer.FailedLoginAttempts = 0;
                developer.LastLogin = DateTime.UtcNow;
                developer.LastLoginIp = GetClientIpAddress();
                developer.LastActivity = DateTime.UtcNow;
                developer.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Generate JWT token
                var token = GenerateJwtToken(developer);

                _logger.LogInformation("Successful login for developer: {Email}", request.Email);

                return Ok(new
                {
                    Token = token,
                    Developer = new
                    {
                        developer.Id,
                        developer.CompanyName,
                        developer.ContactPerson,
                        developer.Email,
                        developer.Status,
                        developer.SubscriptionTier,
                        developer.HasApiAccess
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Auth/register
        [HttpPost("register")]
        public async Task<ActionResult<object>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.CompanyName))
                {
                    return BadRequest("Email and company name are required");
                }

                // Check if email already exists
                if (await _context.Developers.AnyAsync(d => d.Email == request.Email))
                {
                    return BadRequest("Email address already exists");
                }

                // Create new developer
                var developer = new Developer
                {
                    CompanyName = request.CompanyName,
                    ContactPerson = request.ContactPerson ?? request.CompanyName,
                    Email = request.Email,
                    Phone = request.Phone,
                    Website = request.Website,
                    Description = request.Description,
                    Status = "Active",
                    SubscriptionTier = "Free",
                    SubscriptionStartDate = DateTime.UtcNow,
                    IsAutoRenewal = true,
                    NextBillingDate = DateTime.UtcNow.AddMonths(1),
                    MonthlyRequestLimit = 1000,
                    MonthlySpendingLimit = 10.00m,
                    HasApiAccess = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Developers.Add(developer);
                await _context.SaveChangesAsync();

                // Generate JWT token
                var token = GenerateJwtToken(developer);

                _logger.LogInformation("New developer registered: {Email}", request.Email);

                return Ok(new
                {
                    Token = token,
                    Developer = new
                    {
                        developer.Id,
                        developer.CompanyName,
                        developer.ContactPerson,
                        developer.Email,
                        developer.Status,
                        developer.SubscriptionTier,
                        developer.HasApiAccess
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", request.Email);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Auth/refresh
        [HttpPost("refresh")]
        [Authorize]
        public async Task<ActionResult<object>> RefreshToken()
        {
            try
            {
                var developerId = GetCurrentDeveloperId();
                if (developerId == null)
                {
                    return Unauthorized();
                }

                var developer = await _context.Developers.FindAsync(developerId);
                if (developer == null || developer.Status != "Active")
                {
                    return Unauthorized();
                }

                // Generate new JWT token
                var token = GenerateJwtToken(developer);

                _logger.LogInformation("Token refreshed for developer: {Email}", developer.Email);

                return Ok(new
                {
                    Token = token,
                    Developer = new
                    {
                        developer.Id,
                        developer.CompanyName,
                        developer.ContactPerson,
                        developer.Email,
                        developer.Status,
                        developer.SubscriptionTier,
                        developer.HasApiAccess
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Auth/logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var developerId = GetCurrentDeveloperId();
                if (developerId != null)
                {
                    var developer = await _context.Developers.FindAsync(developerId);
                    if (developer != null)
                    {
                        developer.LastActivity = DateTime.UtcNow;
                        developer.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();

                        _logger.LogInformation("Developer logged out: {Email}", developer.Email);
                    }
                }

                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Auth/profile
        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<object>> GetProfile()
        {
            try
            {
                var developerId = GetCurrentDeveloperId();
                if (developerId == null)
                {
                    return Unauthorized();
                }

                var developer = await _context.Developers
                    .Include(d => d.ApiKeys)
                    .Include(d => d.Subscriptions)
                    .FirstOrDefaultAsync(d => d.Id == developerId);

                if (developer == null)
                {
                    return NotFound();
                }

                return Ok(new
                {
                    developer.Id,
                    developer.CompanyName,
                    developer.ContactPerson,
                    developer.Email,
                    developer.Phone,
                    developer.Website,
                    developer.Description,
                    developer.Status,
                    developer.SubscriptionTier,
                    developer.SubscriptionStartDate,
                    developer.NextBillingDate,
                    developer.MonthlyRequestLimit,
                    developer.CurrentMonthRequests,
                    developer.MonthlySpendingLimit,
                    developer.CurrentMonthSpending,
                    developer.HasApiAccess,
                    developer.LastApiAccess,
                    developer.TotalApiCalls,
                    developer.SuccessfulApiCalls,
                    developer.FailedApiCalls,
                    developer.IsTwoFactorEnabled,
                    developer.LastLogin,
                    developer.LastActivity,
                    ApiKeys = developer.ApiKeys.Select(k => new
                    {
                        k.Id,
                        k.Name,
                        k.Status,
                        k.Type,
                        k.Scope,
                        k.CreatedAt,
                        k.ExpiresAt
                    }),
                    Subscriptions = developer.Subscriptions.Select(s => new
                    {
                        s.Id,
                        s.Status,
                        s.Plan,
                        s.StartDate,
                        s.EndDate,
                        s.MonthlyPrice,
                        s.CurrentMonthRequests,
                        s.CurrentMonthCost
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving profile");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/Auth/profile
        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            try
            {
                var developerId = GetCurrentDeveloperId();
                if (developerId == null)
                {
                    return Unauthorized();
                }

                var developer = await _context.Developers.FindAsync(developerId);
                if (developer == null)
                {
                    return NotFound();
                }

                // Update fields
                developer.CompanyName = request.CompanyName ?? developer.CompanyName;
                developer.ContactPerson = request.ContactPerson ?? developer.ContactPerson;
                developer.Phone = request.Phone;
                developer.Website = request.Website;
                developer.Description = request.Description;
                developer.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Profile updated for developer: {Email}", developer.Email);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                return StatusCode(500, "Internal server error");
            }
        }

        private string GenerateJwtToken(Developer developer)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "default-key-for-development");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, developer.Id.ToString()),
                    new Claim(ClaimTypes.Email, developer.Email),
                    new Claim(ClaimTypes.Name, developer.CompanyName),
                    new Claim(ClaimTypes.Role, developer.SubscriptionTier),
                    new Claim("DeveloperId", developer.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private int? GetCurrentDeveloperId()
        {
            var developerIdClaim = User.FindFirst("DeveloperId");
            if (developerIdClaim != null && int.TryParse(developerIdClaim.Value, out int developerId))
            {
                return developerId;
            }
            return null;
        }

        private string GetClientIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateProfileRequest
    {
        public string? CompanyName { get; set; }
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
    }
} 