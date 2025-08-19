using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class ApiSubscription
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Suspended, Cancelled, Expired
        
        [Required]
        [StringLength(20)]
        public string Plan { get; set; } = "Free"; // Free, Basic, Premium, Enterprise, Custom
        
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? EndDate { get; set; }
        
        public DateTime? TrialEndDate { get; set; }
        
        public bool IsTrial { get; set; } = false;
        
        public bool IsAutoRenewal { get; set; } = true;
        
        public DateTime? NextBillingDate { get; set; }
        
        // Usage limits
        public int? MonthlyRequestLimit { get; set; }
        
        public int? DailyRequestLimit { get; set; }
        
        public int? ConcurrentRequestLimit { get; set; }
        
        public int CurrentMonthRequests { get; set; } = 0;
        
        public int CurrentDayRequests { get; set; } = 0;
        
        // Pricing
        public decimal MonthlyPrice { get; set; } = 0.00m;
        
        public decimal? SetupFee { get; set; }
        
        public decimal? OveragePricePerRequest { get; set; }
        
        public decimal CurrentMonthCost { get; set; } = 0.00m;
        
        // Features
        public bool HasPrioritySupport { get; set; } = false;
        
        public bool HasAdvancedAnalytics { get; set; } = false;
        
        public bool HasCustomRateLimits { get; set; } = false;
        
        public bool HasWebhookSupport { get; set; } = false;
        
        public bool HasMockingSupport { get; set; } = false;
        
        public bool HasSandboxAccess { get; set; } = false;
        
        // Custom settings
        public string? CustomSettings { get; set; } // JSON string
        
        public List<string> AllowedEndpoints { get; set; } = new();
        
        public List<string> BlockedEndpoints { get; set; } = new();
        
        // Notifications
        public bool SendUsageAlerts { get; set; } = true;
        
        public bool SendBillingAlerts { get; set; } = true;
        
        public int? UsageAlertThreshold { get; set; } // Percentage
        
        public decimal? BillingAlertThreshold { get; set; }
        
        // Metadata
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public string? Metadata { get; set; } // JSON string
        
        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public DateTime? CancelledAt { get; set; }
        
        [StringLength(500)]
        public string? CancellationReason { get; set; }
        
        // Foreign keys
        public int DeveloperId { get; set; }
        public virtual Developer Developer { get; set; } = null!;
        
        public int ApiDefinitionId { get; set; }
        public virtual ApiDefinition ApiDefinition { get; set; } = null!;
        
        // Navigation properties
        public virtual ICollection<BillingRecord> BillingRecords { get; set; } = new List<BillingRecord>();
        public virtual ICollection<SubscriptionChange> Changes { get; set; } = new List<SubscriptionChange>();
    }
} 