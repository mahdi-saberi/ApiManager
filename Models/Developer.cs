using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class Developer
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string ContactPerson { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string? Phone { get; set; }
        
        [StringLength(200)]
        public string? Website { get; set; }
        
        [StringLength(500)]
        public string? Address { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Suspended, Banned, Inactive
        
        [Required]
        [StringLength(20)]
        public string SubscriptionTier { get; set; } = "Free"; // Free, Basic, Premium, Enterprise
        
        public DateTime SubscriptionStartDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? SubscriptionEndDate { get; set; }
        
        public bool IsAutoRenewal { get; set; } = true;
        
        // Billing information
        [StringLength(100)]
        public string? BillingAddress { get; set; }
        
        [StringLength(50)]
        public string? BillingCity { get; set; }
        
        [StringLength(50)]
        public string? BillingCountry { get; set; }
        
        [StringLength(20)]
        public string? BillingPostalCode { get; set; }
        
        [StringLength(50)]
        public string? TaxId { get; set; }
        
        // Usage limits
        public int MonthlyRequestLimit { get; set; } = 1000;
        
        public int CurrentMonthRequests { get; set; } = 0;
        
        public decimal MonthlySpendingLimit { get; set; } = 100.00m;
        
        public decimal CurrentMonthSpending { get; set; } = 0.00m;
        
        // API access
        public bool HasApiAccess { get; set; } = true;
        
        public DateTime? LastApiAccess { get; set; }
        
        public int TotalApiCalls { get; set; } = 0;
        
        public int SuccessfulApiCalls { get; set; } = 0;
        
        public int FailedApiCalls { get; set; } = 0;
        
        // Security
        public bool IsTwoFactorEnabled { get; set; } = false;
        
        public DateTime? LastLogin { get; set; }
        
        public string? LastLoginIp { get; set; }
        
        public int FailedLoginAttempts { get; set; } = 0;
        
        public DateTime? LockoutEnd { get; set; }
        
        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public DateTime? LastActivity { get; set; }
        
        public DateTime? NextBillingDate { get; set; }
        
        // Navigation properties
        public virtual ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
        public virtual ICollection<ApiSubscription> Subscriptions { get; set; } = new List<ApiSubscription>();
        public virtual ICollection<ApiUsage> UsageLogs { get; set; } = new List<ApiUsage>();
        public virtual ICollection<BillingRecord> BillingRecords { get; set; } = new List<BillingRecord>();
        public virtual ICollection<DeveloperNotification> Notifications { get; set; } = new List<DeveloperNotification>();
    }
} 