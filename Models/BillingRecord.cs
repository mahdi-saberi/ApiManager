using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class BillingRecord
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Type { get; set; } = "Subscription"; // Subscription, Usage, Setup, Refund, Credit
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Paid, Failed, Cancelled, Refunded
        
        public DateTime BillingDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? DueDate { get; set; }
        
        public DateTime? PaidDate { get; set; }
        
        // Amount details
        public decimal Amount { get; set; } = 0.00m;
        
        public decimal TaxAmount { get; set; } = 0.00m;
        
        public decimal TotalAmount { get; set; } = 0.00m;
        
        public decimal? DiscountAmount { get; set; }
        
        public decimal? RefundAmount { get; set; }
        
        [StringLength(10)]
        public string Currency { get; set; } = "USD";
        
        // Usage details
        public int? RequestCount { get; set; }
        
        public int? OverageRequests { get; set; }
        
        public decimal? PricePerRequest { get; set; }
        
        public string? UsagePeriod { get; set; } // e.g., "2024-01"
        
        // Payment details
        [StringLength(50)]
        public string? PaymentMethod { get; set; }
        
        [StringLength(100)]
        public string? TransactionId { get; set; }
        
        [StringLength(100)]
        public string? PaymentGateway { get; set; }
        
        [StringLength(20)]
        public string? PaymentStatus { get; set; }
        
        // Billing address
        [StringLength(100)]
        public string? BillingAddress { get; set; }
        
        [StringLength(50)]
        public string? BillingCity { get; set; }
        
        [StringLength(50)]
        public string? BillingCountry { get; set; }
        
        [StringLength(20)]
        public string? BillingPostalCode { get; set; }
        
        // Tax information
        [StringLength(50)]
        public string? TaxId { get; set; }
        
        public decimal? TaxRate { get; set; }
        
        [StringLength(100)]
        public string? TaxDescription { get; set; }
        
        // Notes and metadata
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public string? Metadata { get; set; } // JSON string
        
        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign keys
        public int DeveloperId { get; set; }
        public virtual Developer Developer { get; set; } = null!;
        
        public int? ApiSubscriptionId { get; set; }
        public virtual ApiSubscription? ApiSubscription { get; set; }
        
        public int? ApiDefinitionId { get; set; }
        public virtual ApiDefinition? ApiDefinition { get; set; }
        
        // Navigation properties
        public virtual ICollection<BillingLineItem> LineItems { get; set; } = new List<BillingLineItem>();
        public virtual ICollection<PaymentAttempt> PaymentAttempts { get; set; } = new List<PaymentAttempt>();
    }
} 