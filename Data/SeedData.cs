using ApiManager.Data;
using ApiManager.Models;

namespace ApiManager.Data
{
    public static class SeedData
    {
        public static void Initialize(ApiManagerContext context)
        {
            if (context.ApiDefinitions.Any())
            {
                return;   // DB has been seeded
            }

            // Create sample API definitions
            var weatherApi = new ApiDefinition
            {
                Name = "Weather API",
                Description = "A comprehensive weather information API providing current conditions, forecasts, and historical data",
                Version = "1.0.0",
                Status = "Published",
                Protocol = "REST",
                BaseUrl = "https://api.weather.com/v1",
                DocumentationUrl = "https://docs.weather.com",
                IsMockEnabled = true,
                MockUrl = "https://mock.weather.com",
                IsRateLimited = true,
                RateLimitPerMinute = 60,
                RateLimitPerHour = 1000,
                RequiresAuthentication = true,
                AuthenticationType = "API Key",
                OpenApiSpec = "{\"openapi\":\"3.0.0\",\"info\":{\"title\":\"Weather API\",\"version\":\"1.0.0\"}}",
                Tags = new List<string> { "weather", "forecast", "environmental" },
                Environment = "Production",
                HealthCheckEndpoint = "/health",
                HealthCheckTimeout = 30,
                IsCachingEnabled = true,
                CacheTimeout = 300,
                IsMonitoringEnabled = true,
                IsLoggingEnabled = true,
                PricePerRequest = 0.001m,
                FreeRequestsPerMonth = 1000,
                PricingTier = "Basic"
            };

            var paymentApi = new ApiDefinition
            {
                Name = "Payment Gateway API",
                Description = "Secure payment processing API supporting multiple payment methods and currencies",
                Version = "2.1.0",
                Status = "Published",
                Protocol = "REST",
                BaseUrl = "https://api.payments.com/v2",
                DocumentationUrl = "https://docs.payments.com",
                IsMockEnabled = true,
                MockUrl = "https://sandbox.payments.com",
                IsRateLimited = true,
                RateLimitPerMinute = 100,
                RateLimitPerHour = 5000,
                RequiresAuthentication = true,
                AuthenticationType = "OAuth2",
                OpenApiSpec = "{\"openapi\":\"3.0.0\",\"info\":{\"title\":\"Payment API\",\"version\":\"2.1.0\"}}",
                Tags = new List<string> { "payment", "financial", "ecommerce" },
                Environment = "Production",
                HealthCheckEndpoint = "/health",
                HealthCheckTimeout = 15,
                IsCachingEnabled = false,
                IsMonitoringEnabled = true,
                IsLoggingEnabled = true,
                PricePerRequest = 0.01m,
                FreeRequestsPerMonth = 100,
                PricingTier = "Premium"
            };

            context.ApiDefinitions.AddRange(weatherApi, paymentApi);

            // Create sample developers
            var developer1 = new Developer
            {
                CompanyName = "TechCorp Solutions",
                ContactPerson = "John Smith",
                Email = "john@techcorp.com",
                Phone = "+1-555-0123",
                Website = "https://techcorp.com",
                Description = "Leading technology solutions provider",
                Status = "Active",
                SubscriptionTier = "Premium",
                SubscriptionStartDate = DateTime.UtcNow.AddMonths(-3),
                IsAutoRenewal = true,
                NextBillingDate = DateTime.UtcNow.AddMonths(1),
                MonthlyRequestLimit = 10000,
                MonthlySpendingLimit = 500.00m,
                HasApiAccess = true,
                LastApiAccess = DateTime.UtcNow.AddHours(-2),
                TotalApiCalls = 25000,
                SuccessfulApiCalls = 24800,
                FailedApiCalls = 200,
                IsTwoFactorEnabled = true,
                LastLogin = DateTime.UtcNow.AddDays(-1),
                LastLoginIp = "192.168.1.100"
            };

            var developer2 = new Developer
            {
                CompanyName = "StartupXYZ",
                ContactPerson = "Jane Doe",
                Email = "jane@startupxyz.com",
                Phone = "+1-555-0456",
                Website = "https://startupxyz.com",
                Description = "Innovative startup in fintech",
                Status = "Active",
                SubscriptionTier = "Basic",
                SubscriptionStartDate = DateTime.UtcNow.AddMonths(-1),
                IsAutoRenewal = true,
                NextBillingDate = DateTime.UtcNow.AddMonths(1),
                MonthlyRequestLimit = 5000,
                MonthlySpendingLimit = 100.00m,
                HasApiAccess = true,
                LastApiAccess = DateTime.UtcNow.AddHours(-5),
                TotalApiCalls = 8000,
                SuccessfulApiCalls = 7800,
                FailedApiCalls = 200,
                IsTwoFactorEnabled = false,
                LastLogin = DateTime.UtcNow.AddDays(-2),
                LastLoginIp = "10.0.0.50"
            };

            context.Developers.AddRange(developer1, developer2);

            // Create sample API keys
            var apiKey1 = new ApiKey
            {
                Name = "Production Key",
                Key = "prod_key_" + Guid.NewGuid().ToString("N"),
                Description = "Production API key for TechCorp",
                Status = "Active",
                Type = "API Key",
                Scope = "Read",
                ExpiresAt = DateTime.UtcNow.AddYears(1),
                DailyRequestLimit = 1000,
                MonthlyRequestLimit = 10000,
                RateLimitPerMinute = 60,
                RateLimitPerHour = 1000,
                AllowedIps = new List<string> { "192.168.1.0/24", "10.0.0.0/8" },
                GrantedPermissions = new List<string> { "weather:read", "forecast:read" },
                IsTestKey = false,
                Environment = "Production",
                DeveloperId = 1,
                ApiDefinitionId = 1
            };

            var apiKey2 = new ApiKey
            {
                Name = "Sandbox Key",
                Key = "sandbox_key_" + Guid.NewGuid().ToString("N"),
                Description = "Sandbox API key for testing",
                Status = "Active",
                Type = "API Key",
                Scope = "Read",
                ExpiresAt = DateTime.UtcNow.AddMonths(6),
                DailyRequestLimit = 100,
                MonthlyRequestLimit = 1000,
                RateLimitPerMinute = 10,
                RateLimitPerHour = 100,
                GrantedPermissions = new List<string> { "weather:read", "forecast:read" },
                IsTestKey = true,
                Environment = "Development",
                DeveloperId = 1,
                ApiDefinitionId = 1
            };

            context.ApiKeys.AddRange(apiKey1, apiKey2);

            // Create sample API endpoints
            var weatherCurrentEndpoint = new ApiEndpoint
            {
                Name = "Get Current Weather",
                HttpMethod = "GET",
                Path = "/current",
                Description = "Retrieve current weather conditions for a specific location",
                Status = "Active",
                RequiresAuthentication = true,
                RequiresAuthorization = true,
                RequiredRole = "User",
                RateLimitPerMinute = 60,
                IsCachingEnabled = true,
                CacheTimeout = 300,
                IsMockEnabled = true,
                MockResponse = "{\"temperature\": 22, \"condition\": \"Sunny\"}",
                ValidateRequest = true,
                ValidateResponse = true,
                ExpectedResponseTime = 200,
                Timeout = 5000,
                IsPublic = false,
                ApiDefinitionId = 1
            };

            var weatherForecastEndpoint = new ApiEndpoint
            {
                Name = "Get Weather Forecast",
                HttpMethod = "GET",
                Path = "/forecast",
                Description = "Retrieve weather forecast for upcoming days",
                Status = "Active",
                RequiresAuthentication = true,
                RequiresAuthorization = true,
                RequiredRole = "User",
                RateLimitPerMinute = 30,
                IsCachingEnabled = true,
                CacheTimeout = 1800,
                IsMockEnabled = true,
                MockResponse = "{\"forecast\": [{\"day\": \"Today\", \"temperature\": 25}]}",
                ValidateRequest = true,
                ValidateResponse = true,
                ExpectedResponseTime = 300,
                Timeout = 10000,
                IsPublic = false,
                ApiDefinitionId = 1
            };

            context.ApiEndpoints.AddRange(weatherCurrentEndpoint, weatherForecastEndpoint);

            // Create sample API parameters
            var locationParam = new ApiParameter
            {
                Name = "location",
                Location = "Query",
                DataType = "string",
                Format = "city,country",
                IsRequired = true,
                Description = "City and country code (e.g., 'London,UK')",
                Example = "London,UK",
                MinLength = 3,
                MaxLength = 100,
                Pattern = "^[a-zA-Z\\s,]+$",
                ApiEndpointId = 1
            };

            var unitsParam = new ApiParameter
            {
                Name = "units",
                Location = "Query",
                DataType = "string",
                IsRequired = false,
                Description = "Units for temperature (metric, imperial)",
                Example = "metric",
                DefaultValue = "metric",
                EnumValues = "[\"metric\", \"imperial\"]",
                ApiEndpointId = 1
            };

            context.ApiParameters.AddRange(locationParam, unitsParam);

            // Create sample API responses
            var successResponse = new ApiResponse
            {
                HttpStatusCode = 200,
                Description = "Successful response with weather data",
                ResponseType = "Success",
                ResponseSchema = "{\"type\": \"object\", \"properties\": {\"temperature\": {\"type\": \"number\"}}}",
                ExampleResponse = "{\"temperature\": 22, \"condition\": \"Sunny\", \"humidity\": 65}",
                ContentTypes = new List<string> { "application/json" },
                IsDefault = true,
                IsCacheable = true,
                CacheTimeout = 300,
                ApiEndpointId = 1
            };

            var errorResponse = new ApiResponse
            {
                HttpStatusCode = 400,
                Description = "Bad request - invalid parameters",
                ResponseType = "ClientError",
                ErrorCode = "INVALID_LOCATION",
                ErrorMessage = "Invalid location parameter provided",
                ContentTypes = new List<string> { "application/json" },
                IsDefault = false,
                ApiEndpointId = 1
            };

            context.ApiResponses.AddRange(successResponse, errorResponse);

            // Create sample API subscriptions
            var subscription1 = new ApiSubscription
            {
                Status = "Active",
                Plan = "Premium",
                StartDate = DateTime.UtcNow.AddMonths(-3),
                IsAutoRenewal = true,
                NextBillingDate = DateTime.UtcNow.AddMonths(1),
                MonthlyRequestLimit = 10000,
                DailyRequestLimit = 1000,
                ConcurrentRequestLimit = 10,
                CurrentMonthRequests = 8500,
                CurrentDayRequests = 150,
                MonthlyPrice = 99.99m,
                OveragePricePerRequest = 0.001m,
                CurrentMonthCost = 85.00m,
                HasPrioritySupport = true,
                HasAdvancedAnalytics = true,
                HasCustomRateLimits = true,
                HasWebhookSupport = true,
                HasMockingSupport = true,
                HasSandboxAccess = true,
                SendUsageAlerts = true,
                SendBillingAlerts = true,
                UsageAlertThreshold = 80,
                BillingAlertThreshold = 90.00m,
                DeveloperId = 1,
                ApiDefinitionId = 1
            };

            var subscription2 = new ApiSubscription
            {
                Status = "Active",
                Plan = "Basic",
                StartDate = DateTime.UtcNow.AddMonths(-1),
                IsAutoRenewal = true,
                NextBillingDate = DateTime.UtcNow.AddMonths(1),
                MonthlyRequestLimit = 5000,
                DailyRequestLimit = 500,
                ConcurrentRequestLimit = 5,
                CurrentMonthRequests = 3200,
                CurrentDayRequests = 120,
                MonthlyPrice = 29.99m,
                OveragePricePerRequest = 0.002m,
                CurrentMonthCost = 29.99m,
                HasPrioritySupport = false,
                HasAdvancedAnalytics = false,
                HasCustomRateLimits = false,
                HasWebhookSupport = false,
                HasMockingSupport = true,
                HasSandboxAccess = true,
                SendUsageAlerts = true,
                SendBillingAlerts = true,
                UsageAlertThreshold = 90,
                BillingAlertThreshold = 95.00m,
                DeveloperId = 2,
                ApiDefinitionId = 1
            };

            context.ApiSubscriptions.AddRange(subscription1, subscription2);

            // Create sample billing records
            var billingRecord1 = new BillingRecord
            {
                InvoiceNumber = "INV-2024-001",
                Type = "Subscription",
                Status = "Paid",
                BillingDate = DateTime.UtcNow.AddDays(-30),
                DueDate = DateTime.UtcNow.AddDays(-30),
                PaidDate = DateTime.UtcNow.AddDays(-30),
                Amount = 99.99m,
                TaxAmount = 8.00m,
                TotalAmount = 107.99m,
                Currency = "USD",
                RequestCount = 8500,
                PaymentMethod = "Credit Card",
                TransactionId = "TXN-12345",
                PaymentGateway = "Stripe",
                PaymentStatus = "Completed",
                DeveloperId = 1,
                ApiSubscriptionId = 1
            };

            var billingRecord2 = new BillingRecord
            {
                InvoiceNumber = "INV-2024-002",
                Type = "Subscription",
                Status = "Paid",
                BillingDate = DateTime.UtcNow.AddDays(-30),
                DueDate = DateTime.UtcNow.AddDays(-30),
                PaidDate = DateTime.UtcNow.AddDays(-30),
                Amount = 29.99m,
                TaxAmount = 2.40m,
                TotalAmount = 32.39m,
                Currency = "USD",
                RequestCount = 3200,
                PaymentMethod = "Credit Card",
                TransactionId = "TXN-12346",
                PaymentGateway = "Stripe",
                PaymentStatus = "Completed",
                DeveloperId = 2,
                ApiSubscriptionId = 2
            };

            context.BillingRecords.AddRange(billingRecord1, billingRecord2);

            // Create sample API usage logs
            var usageLog1 = new ApiUsage
            {
                HttpMethod = "GET",
                RequestUrl = "/api/weather/v1/current?location=London,UK&units=metric",
                RequestId = Guid.NewGuid().ToString(),
                CorrelationId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow.AddHours(-2),
                ResponseTime = DateTime.UtcNow.AddHours(-2).AddMilliseconds(150),
                ResponseTimeMs = 150,
                Status = "Success",
                HttpStatusCode = 200,
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
                ClientIp = "192.168.1.100",
                Referer = "https://techcorp.com/weather-app",
                Country = "United States",
                City = "New York",
                Region = "NY",
                RequestSizeBytes = 150,
                ResponseSizeBytes = 450,
                DatabaseQueryCount = 2,
                DatabaseQueryTimeMs = 25,
                CacheHitCount = 1,
                CacheMissCount = 0,
                Cost = 0.001m,
                PricingTier = "Premium",
                IsBillable = true,
                IsAuthenticated = true,
                IsAuthorized = true,
                AuthenticationMethod = "API Key",
                AuthorizationLevel = "User",
                IsRateLimited = false,
                RemainingRequests = 999,
                ApiDefinitionId = 1,
                ApiEndpointId = 1,
                DeveloperId = 1,
                ApiKeyId = 1
            };

            var usageLog2 = new ApiUsage
            {
                HttpMethod = "GET",
                RequestUrl = "/api/weather/v1/forecast?location=Paris,FR&days=7",
                RequestId = Guid.NewGuid().ToString(),
                CorrelationId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.UtcNow.AddHours(-1),
                ResponseTime = DateTime.UtcNow.AddHours(-1).AddMilliseconds(280),
                ResponseTimeMs = 280,
                Status = "Success",
                HttpStatusCode = 200,
                UserAgent = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36",
                ClientIp = "10.0.0.50",
                Referer = "https://startupxyz.com/forecast",
                Country = "United States",
                City = "San Francisco",
                Region = "CA",
                RequestSizeBytes = 180,
                ResponseSizeBytes = 1200,
                DatabaseQueryCount = 3,
                DatabaseQueryTimeMs = 45,
                CacheHitCount = 0,
                CacheMissCount = 1,
                Cost = 0.001m,
                PricingTier = "Basic",
                IsBillable = true,
                IsAuthenticated = true,
                IsAuthorized = true,
                AuthenticationMethod = "API Key",
                AuthorizationLevel = "User",
                IsRateLimited = false,
                RemainingRequests = 499,
                ApiDefinitionId = 1,
                ApiEndpointId = 2,
                DeveloperId = 2,
                ApiKeyId = 2
            };

            context.ApiUsages.AddRange(usageLog1, usageLog2);

            // Create sample developer notifications
            var notification1 = new DeveloperNotification
            {
                Title = "Usage Alert",
                Message = "You have used 85% of your monthly API requests. Consider upgrading your plan for unlimited access.",
                Type = "Warning",
                Priority = "Normal",
                Status = "Unread",
                Category = "Usage",
                Tags = new List<string> { "usage", "alert", "upgrade" },
                ActionUrl = "/dashboard/upgrade",
                ActionText = "Upgrade Plan",
                DeveloperId = 1
            };

            var notification2 = new DeveloperNotification
            {
                Title = "Welcome to Weather API",
                Message = "Thank you for subscribing to our Weather API! Check out our documentation to get started quickly.",
                Type = "Info",
                Priority = "Low",
                Status = "Unread",
                Category = "Feature",
                Tags = new List<string> { "welcome", "onboarding", "documentation" },
                ActionUrl = "/docs",
                ActionText = "View Documentation",
                DeveloperId = 2
            };

            context.DeveloperNotifications.AddRange(notification1, notification2);

            context.SaveChanges();
        }
    }
}
