using Microsoft.AspNetCore.Mvc;
using ApiManager.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Controllers
{
    public class YarpManagementController : Controller
    {
        private readonly ApiManagerContext _context;

        public YarpManagementController(ApiManagerContext context)
        {
            _context = context;
        }

        // GET: /YarpManagement
        public IActionResult Index()
        {
            return View();
        }

        // GET: /api/YarpManagement/GetProxyStatus
        [HttpGet]
        [Route("api/[controller]/GetProxyStatus")]
        public IActionResult GetProxyStatus()
        {
            var status = new
            {
                status = "Active",
                lastUpdated = DateTime.UtcNow,
                message = "YARP proxy is running successfully"
            };

            return Ok(status);
        }

        // GET: /api/YarpManagement/GetRoutes
        [HttpGet]
        [Route("api/[controller]/GetRoutes")]
        public IActionResult GetRoutes()
        {
            var routes = new[]
            {
                new { routeId = "api-users", clusterId = "users-api-cluster", path = "/api/users/{**catch-all}" },
                new { routeId = "api-products", clusterId = "products-api-cluster", path = "/api/products/{**catch-all}" },
                new { routeId = "api-orders", clusterId = "orders-api-cluster", path = "/api/orders/{**catch-all}" },
                new { routeId = "api-payments", clusterId = "payments-api-cluster", path = "/api/payments/{**catch-all}" }
            };

            return Ok(routes);
        }

        // GET: /api/YarpManagement/GetClusters
        [HttpGet]
        [Route("api/[controller]/GetClusters")]
        public IActionResult GetClusters()
        {
            var clusters = new[]
            {
                new { 
                    clusterId = "users-api-cluster", 
                    destinations = new[] { "https://users-api.example.com" },
                    loadBalancingPolicy = "RoundRobin"
                },
                new { 
                    clusterId = "products-api-cluster", 
                    destinations = new[] { "https://products-api.example.com" },
                    loadBalancingPolicy = "RoundRobin"
                },
                new { 
                    clusterId = "orders-api-cluster", 
                    destinations = new[] { "https://orders-api.example.com" },
                    loadBalancingPolicy = "RoundRobin"
                },
                new { 
                    clusterId = "payments-api-cluster", 
                    destinations = new[] { "https://payments-api.example.com" },
                    loadBalancingPolicy = "RoundRobin"
                }
            };

            return Ok(clusters);
        }

        // GET: /api/YarpManagement/GetHealthStatus
        [HttpGet]
        [Route("api/[controller]/GetHealthStatus")]
        public IActionResult GetHealthStatus()
        {
            var healthStatus = new[]
            {
                new { name = "Users API", status = "Healthy", lastCheck = DateTime.UtcNow.ToString("HH:mm:ss") },
                new { name = "Products API", status = "Healthy", lastCheck = DateTime.UtcNow.ToString("HH:mm:ss") },
                new { name = "Orders API", status = "Healthy", lastCheck = DateTime.UtcNow.ToString("HH:mm:ss") },
                new { name = "Payments API", status = "Healthy", lastCheck = DateTime.UtcNow.ToString("HH:mm:ss") }
            };

            return Ok(healthStatus);
        }

        // GET: /api/YarpManagement/GetMetrics
        [HttpGet]
        [Route("api/[controller]/GetMetrics")]
        public IActionResult GetMetrics()
        {
            var metrics = new
            {
                totalRequests = 1250,
                successfulRequests = 1180,
                failedRequests = 70,
                averageResponseTime = 245,
                errorRate = 5.6
            };

            return Ok(metrics);
        }

        // GET: /api/YarpManagement/GetApiKeyUsage
        [HttpGet]
        [Route("api/[controller]/GetApiKeyUsage")]
        public async Task<IActionResult> GetApiKeyUsage()
        {
            try
            {
                var usage = await _context.ApiKeys
                    .Include(ak => ak.Developer)
                    .Select(ak => new
                    {
                        apiKey = ak.Key,
                        developerName = ak.Developer.CompanyName,
                        requestCount = _context.ApiUsages.Count(au => au.ApiKeyId == ak.Id),
                        lastUsed = _context.ApiUsages
                            .Where(au => au.ApiKeyId == ak.Id)
                            .OrderByDescending(au => au.Timestamp)
                            .Select(au => au.Timestamp)
                            .FirstOrDefault(),
                        isActive = ak.Status == "Active"
                    })
                    .Take(10)
                    .ToListAsync();

                return Ok(usage);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "خطا در بارگذاری اطلاعات API Keys", details = ex.Message });
            }
        }

        // GET: /api/YarpManagement/GetApiKeyAnalytics
        [HttpGet]
        [Route("api/[controller]/GetApiKeyAnalytics")]
        public async Task<IActionResult> GetApiKeyAnalytics()
        {
            try
            {
                var analytics = await _context.ApiUsages
                    .GroupBy(au => au.Timestamp.Date)
                    .Select(g => new
                    {
                        date = g.Key,
                        requestCount = g.Count(),
                        averageResponseTime = g.Average(u => u.ResponseTimeMs),
                        errorCount = g.Count(u => u.HttpStatusCode >= 400)
                    })
                    .OrderByDescending(a => a.date)
                    .Take(30)
                    .ToListAsync();

                return Ok(analytics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "خطا در بارگذاری تحلیل‌ها", details = ex.Message });
            }
        }
    }
} 