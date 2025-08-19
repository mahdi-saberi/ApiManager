using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class ApiKey
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string Key { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Description { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Suspended, Expired, Revoked
        
        [Required]
        [StringLength(20)]
        public string Type { get; set; } = "API Key"; // API Key, JWT Token, OAuth2 Token
        
        [Required]
        [StringLength(20)]
        public string Scope { get; set; } = "Read"; // Read, Write, Admin, Custom
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ExpiresAt { get; set; }
        
        public DateTime? LastUsed { get; set; }
        
        public DateTime? RevokedAt { get; set; }
        
        [StringLength(500)]
        public string? RevocationReason { get; set; }
        
        // Usage limits
        public int? DailyRequestLimit { get; set; }
        
        public int? MonthlyRequestLimit { get; set; }
        
        public int CurrentDayRequests { get; set; } = 0;
        
        public int CurrentMonthRequests { get; set; } = 0;
        
        // Rate limiting
        public int? RateLimitPerMinute { get; set; }
        
        public int? RateLimitPerHour { get; set; }
        
        // IP restrictions
        public List<string> AllowedIps { get; set; } = new();
        
        public List<string> BlockedIps { get; set; } = new();
        
        // Referrer restrictions
        public List<string> AllowedReferrers { get; set; } = new();
        
        public List<string> BlockedReferrers { get; set; } = new();
        
        // User agent restrictions
        public List<string> AllowedUserAgents { get; set; } = new();
        
        public List<string> BlockedUserAgents { get; set; } = new();
        
        // Permissions
        public List<string> GrantedPermissions { get; set; } = new();
        
        public List<string> DeniedPermissions { get; set; } = new();
        
        // Metadata
        public string? Metadata { get; set; } // JSON string for custom data
        
        public bool IsTestKey { get; set; } = false;
        
        public string? Environment { get; set; } // Development, Staging, Production
        
        // Foreign keys
        public int DeveloperId { get; set; }
        public virtual Developer Developer { get; set; } = null!;
        
        public int? ApiDefinitionId { get; set; }
        public virtual ApiDefinition? ApiDefinition { get; set; }
        
        // Navigation properties
        public virtual ICollection<ApiUsage> UsageLogs { get; set; } = new List<ApiUsage>();
        public virtual ICollection<ApiKeyPermission> Permissions { get; set; } = new List<ApiKeyPermission>();
    }
} 