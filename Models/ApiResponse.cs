using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class ApiResponse
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int HttpStatusCode { get; set; } = 200;
        
        [Required]
        [StringLength(100)]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string? ResponseType { get; set; } // Success, Error, Redirect, ClientError, ServerError
        
        // Schema information
        public string? ResponseSchema { get; set; } // JSON Schema
        
        public string? ExampleResponse { get; set; }
        
        public string? ExampleHeaders { get; set; } // JSON string
        
        // Content types
        public List<string> ContentTypes { get; set; } = new() { "application/json" };
        
        public bool IsDefault { get; set; } = false;
        
        // Error details
        [StringLength(100)]
        public string? ErrorCode { get; set; }
        
        [StringLength(500)]
        public string? ErrorMessage { get; set; }
        
        public string? ErrorDetails { get; set; }
        
        // Headers
        public string? RequiredHeaders { get; set; } // JSON string
        
        public string? OptionalHeaders { get; set; } // JSON string
        
        // Documentation
        [StringLength(500)]
        public string? Documentation { get; set; }
        
        public List<string> Tags { get; set; } = new();
        
        // Caching
        public bool IsCacheable { get; set; } = true;
        
        public int? CacheTimeout { get; set; } // seconds
        
        // Security
        public bool RequiresAuthentication { get; set; } = false;
        
        public List<string> RequiredPermissions { get; set; } = new();
        
        // Foreign key
        public int ApiEndpointId { get; set; }
        public virtual ApiEndpoint ApiEndpoint { get; set; } = null!;
    }
} 