using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ApiManager.Models
{
    public class ApiDefinition
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Version { get; set; } = "1.0.0";
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Draft"; // Draft, Testing, Published, Deprecated, Retired
        
        [Required]
        [StringLength(20)]
        public string Protocol { get; set; } = "REST"; // REST, SOAP, GraphQL, gRPC
        
        [Required]
        [StringLength(200)]
        public string BaseUrl { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? DocumentationUrl { get; set; }
        
        [StringLength(200)]
        public string? MockUrl { get; set; }
        
        public bool IsMockEnabled { get; set; } = false;
        
        public bool IsRateLimited { get; set; } = true;
        
        public int RateLimitPerMinute { get; set; } = 100;
        
        public int RateLimitPerHour { get; set; } = 1000;
        
        public bool RequiresAuthentication { get; set; } = true;
        
        [StringLength(50)]
        public string? AuthenticationType { get; set; } // JWT, OAuth2, API Key, None
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public DateTime? PublishedAt { get; set; }
        
        public DateTime? DeprecatedAt { get; set; }
        
        public DateTime? RetiredAt { get; set; }
        
        // OpenAPI/Swagger specification
        public string? OpenApiSpec { get; set; }
        
        // Tags for categorization
        public List<string> Tags { get; set; } = new();
        
        // Environment-specific configurations
        public string? Environment { get; set; } // Development, Staging, Production
        
        // Health check configuration
        public string? HealthCheckEndpoint { get; set; }
        
        public int HealthCheckTimeout { get; set; } = 30;
        
        // Caching configuration
        public bool IsCachingEnabled { get; set; } = true;
        
        public int CacheTimeout { get; set; } = 300; // seconds
        
        // Monitoring configuration
        public bool IsMonitoringEnabled { get; set; } = true;
        
        public bool IsLoggingEnabled { get; set; } = true;
        
        // Pricing and monetization
        public decimal? PricePerRequest { get; set; }
        
        public int? FreeRequestsPerMonth { get; set; }
        
        public string? PricingTier { get; set; } // Free, Basic, Premium, Enterprise
        
        // Navigation properties
        public virtual ICollection<ApiEndpoint> Endpoints { get; set; } = new List<ApiEndpoint>();
        public virtual ICollection<ApiSubscription> Subscriptions { get; set; } = new List<ApiSubscription>();
        public virtual ICollection<ApiUsage> UsageLogs { get; set; } = new List<ApiUsage>();
        public virtual ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
    }
} 