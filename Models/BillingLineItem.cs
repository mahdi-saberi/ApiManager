using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class BillingLineItem
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Type { get; set; } = "Usage"; // Usage, Subscription, Setup, Overage, Discount, Tax
        
        public int? Quantity { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; } = 0.00m;
        
        public decimal Amount { get; set; } = 0.00m;
        
        public decimal? DiscountAmount { get; set; }
        
        public decimal? TaxAmount { get; set; }
        
        public decimal TotalAmount { get; set; } = 0.00m;
        
        // Usage details
        public string? UsagePeriod { get; set; }
        
        public int? RequestCount { get; set; }
        
        public decimal? PricePerRequest { get; set; }
        
        // Metadata
        public string? Metadata { get; set; } // JSON string
        
        // Foreign key
        public int BillingRecordId { get; set; }
        public virtual BillingRecord BillingRecord { get; set; } = null!;
    }
} 