using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class SubscriptionChange
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public string ChangeType { get; set; } = "PlanChange"; // PlanChange, Upgrade, Downgrade, Cancellation, Reactivation
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Cancelled
        
        [StringLength(20)]
        public string? OldPlan { get; set; }
        
        [StringLength(20)]
        public string? NewPlan { get; set; }
        
        public decimal? OldPrice { get; set; }
        
        public decimal? NewPrice { get; set; }
        
        public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ProcessedAt { get; set; }
        
        [StringLength(500)]
        public string? Reason { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public bool RequiresApproval { get; set; } = false;
        
        [StringLength(100)]
        public string? ApprovedBy { get; set; }
        
        public DateTime? ApprovedAt { get; set; }
        
        // Foreign key
        public int ApiSubscriptionId { get; set; }
        public virtual ApiSubscription ApiSubscription { get; set; } = null!;
    }
} 