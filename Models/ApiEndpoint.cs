using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ApiManager.Models
{
    public class ApiEndpoint
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string HttpMethod { get; set; } = "GET"; // GET, POST, PUT, DELETE, PATCH
        
        [Required]
        [StringLength(200)]
        public string Path { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Deprecated, Removed
        
        public bool IsDeprecated { get; set; } = false;
        
        public DateTime? DeprecatedAt { get; set; }
        
        public DateTime? RemovedAt { get; set; }
        
        // Request configuration
        public bool RequiresAuthentication { get; set; } = true;
        
        public bool RequiresAuthorization { get; set; } = true;
        
        [StringLength(100)]
        public string? RequiredRole { get; set; }
        
        [StringLength(100)]
        public string? RequiredPermission { get; set; }
        
        // Rate limiting per endpoint
        public int? RateLimitPerMinute { get; set; }
        
        public int? RateLimitPerHour { get; set; }
        
        // Caching configuration
        public bool IsCachingEnabled { get; set; } = true;
        
        public int? CacheTimeout { get; set; }
        
        // Mock configuration
        public bool IsMockEnabled { get; set; } = false;
        
        public string? MockResponse { get; set; }
        
        public int? MockResponseDelay { get; set; } // milliseconds
        
        // Request/Response schemas
        public string? RequestSchema { get; set; } // JSON Schema
        
        public string? ResponseSchema { get; set; } // JSON Schema
        
        public string? ExampleRequest { get; set; }
        
        public string? ExampleResponse { get; set; }
        
        // Validation rules
        public bool ValidateRequest { get; set; } = true;
        
        public bool ValidateResponse { get; set; } = true;
        
        // Documentation
        public string? Documentation { get; set; }
        
        public List<string> Tags { get; set; } = new();
        
        // Performance metrics
        public int? ExpectedResponseTime { get; set; } // milliseconds
        
        public int? Timeout { get; set; } // milliseconds
        
        // Security
        public bool IsPublic { get; set; } = false;
        
        public List<string> AllowedOrigins { get; set; } = new();
        
        public List<string> BlockedOrigins { get; set; } = new();
        
        // Foreign key
        public int ApiDefinitionId { get; set; }
        public virtual ApiDefinition ApiDefinition { get; set; } = null!;
        
        // Navigation properties
        public virtual ICollection<ApiParameter> Parameters { get; set; } = new List<ApiParameter>();
        public virtual ICollection<ApiResponse> Responses { get; set; } = new List<ApiResponse>();
        public virtual ICollection<ApiUsage> UsageLogs { get; set; } = new List<ApiUsage>();
    }
} 