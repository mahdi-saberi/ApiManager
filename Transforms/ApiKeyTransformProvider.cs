using Microsoft.AspNetCore.Http;
using ApiManager.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Transforms
{
    public class ApiKeyTransformProvider
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<ApiKeyTransformProvider> _logger;

        public ApiKeyTransformProvider(ApiManagerContext context, ILogger<ApiKeyTransformProvider> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> ValidateApiKeyAsync(string apiKey)
        {
            try
            {
                var key = await _context.ApiKeys
                    .Include(k => k.Developer)
                    .FirstOrDefaultAsync(k => k.Key == apiKey);

                if (key == null)
                    return false;

                // Check if key is active
                if (key.Status != "Active")
                    return false;

                // Check if key has expired
                if (key.ExpiresAt.HasValue && key.ExpiresAt.Value < DateTime.UtcNow)
                    return false;

                // Check rate limits
                if (!await CheckRateLimitsAsync(key))
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating API key");
                return false;
            }
        }



        private async Task<bool> CheckRateLimitsAsync(Models.ApiKey apiKey)
        {
            try
            {
                var now = DateTime.UtcNow;
                var today = now.Date;
                var thisMonth = new DateTime(now.Year, now.Month, 1);

                // Check daily limit
                if (apiKey.DailyRequestLimit.HasValue)
                {
                                    var dailyUsage = await _context.ApiUsages
                    .Where(u => u.ApiKeyId == apiKey.Id && u.Timestamp >= today)
                    .CountAsync();

                    if (dailyUsage >= apiKey.DailyRequestLimit.Value)
                        return false;
                }

                // Check monthly limit
                if (apiKey.MonthlyRequestLimit.HasValue)
                {
                                    var monthlyUsage = await _context.ApiUsages
                    .Where(u => u.ApiKeyId == apiKey.Id && u.Timestamp >= thisMonth)
                    .CountAsync();

                    if (monthlyUsage >= apiKey.MonthlyRequestLimit.Value)
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking rate limits");
                return false;
            }
        }

        public async Task LogApiUsageAsync(string apiKey, HttpContext httpContext)
        {
            try
            {
                var key = await _context.ApiKeys.FirstOrDefaultAsync(k => k.Key == apiKey);
                if (key != null)
                {
                    var usage = new Models.ApiUsage
                    {
                        ApiKeyId = key.Id,
                        Timestamp = DateTime.UtcNow,
                        HttpMethod = httpContext.Request.Method,
                        RequestUrl = httpContext.Request.Path + httpContext.Request.QueryString,
                        UserAgent = httpContext.Request.Headers["User-Agent"].FirstOrDefault(),
                        ClientIp = httpContext.Connection.RemoteIpAddress?.ToString(),
                        ResponseTimeMs = 0,
                        HttpStatusCode = 0,
                        RequestSizeBytes = httpContext.Request.ContentLength ?? 0,
                        ResponseSizeBytes = 0
                    };

                    _context.ApiUsages.Add(usage);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging API usage");
            }
        }
    }
} 