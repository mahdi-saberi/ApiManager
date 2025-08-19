using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class ApiKeyPermission
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Permission { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Action { get; set; } = "Allow"; // Allow, Deny
        
        [Required]
        [StringLength(20)]
        public string Scope { get; set; } = "Global"; // Global, API, Endpoint, Resource
        
        [StringLength(100)]
        public string? Resource { get; set; } // Specific resource identifier
        
        [StringLength(100)]
        public string? ApiName { get; set; }
        
        [StringLength(200)]
        public string? EndpointPath { get; set; }
        
        [StringLength(20)]
        public string? HttpMethod { get; set; }
        
        // Conditions
        public string? Conditions { get; set; } // JSON string for complex conditions
        
        public DateTime? ValidFrom { get; set; }
        
        public DateTime? ValidTo { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Priority for conflict resolution
        public int Priority { get; set; } = 0;
        
        // Metadata
        [StringLength(500)]
        public string? Description { get; set; }
        
        public string? Metadata { get; set; } // JSON string
        
        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign key
        public int ApiKeyId { get; set; }
        public virtual ApiKey ApiKey { get; set; } = null!;
    }
} 