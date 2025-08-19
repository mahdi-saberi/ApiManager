using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class ApiUsage
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public string HttpMethod { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string RequestUrl { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string? RequestId { get; set; }
        
        [StringLength(50)]
        public string? CorrelationId { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        public DateTime? ResponseTime { get; set; }
        
        public int ResponseTimeMs { get; set; } = 0;
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Success"; // Success, Error, Timeout, RateLimited
        
        public int HttpStatusCode { get; set; } = 200;
        
        [StringLength(20)]
        public string? ErrorCode { get; set; }
        
        [StringLength(500)]
        public string? ErrorMessage { get; set; }
        
        // Request details
        [StringLength(100)]
        public string? UserAgent { get; set; }
        
        [StringLength(50)]
        public string? ClientIp { get; set; }
        
        [StringLength(100)]
        public string? Referer { get; set; }
        
        [StringLength(50)]
        public string? Country { get; set; }
        
        [StringLength(50)]
        public string? City { get; set; }
        
        [StringLength(50)]
        public string? Region { get; set; }
        
        // Request/Response size
        public long RequestSizeBytes { get; set; } = 0;
        
        public long ResponseSizeBytes { get; set; } = 0;
        
        // Performance metrics
        public int? DatabaseQueryCount { get; set; }
        
        public int? DatabaseQueryTimeMs { get; set; }
        
        public int? CacheHitCount { get; set; }
        
        public int? CacheMissCount { get; set; }
        
        public int? ExternalApiCallCount { get; set; }
        
        public int? ExternalApiCallTimeMs { get; set; }
        
        // Business metrics
        public decimal? Cost { get; set; }
        
        public string? PricingTier { get; set; }
        
        public bool IsBillable { get; set; } = true;
        
        // Security
        public bool IsAuthenticated { get; set; } = false;
        
        public bool IsAuthorized { get; set; } = false;
        
        [StringLength(100)]
        public string? AuthenticationMethod { get; set; }
        
        [StringLength(100)]
        public string? AuthorizationLevel { get; set; }
        
        // Rate limiting
        public bool IsRateLimited { get; set; } = false;
        
        [StringLength(50)]
        public string? RateLimitType { get; set; } // PerMinute, PerHour, PerDay
        
        public int? RemainingRequests { get; set; }
        
        public int? ResetTime { get; set; } // Unix timestamp
        
        // Metadata
        public string? RequestHeaders { get; set; } // JSON string
        
        public string? ResponseHeaders { get; set; } // JSON string
        
        public string? RequestBody { get; set; }
        
        public string? ResponseBody { get; set; }
        
        public string? QueryParameters { get; set; }
        
        public string? PathParameters { get; set; }
        
        // Foreign keys
        public int? ApiDefinitionId { get; set; }
        public virtual ApiDefinition? ApiDefinition { get; set; }
        
        public int? ApiEndpointId { get; set; }
        public virtual ApiEndpoint? ApiEndpoint { get; set; }
        
        public int? DeveloperId { get; set; }
        public virtual Developer? Developer { get; set; }
        
        public int? ApiKeyId { get; set; }
        public virtual ApiKey? ApiKey { get; set; }
    }
} 