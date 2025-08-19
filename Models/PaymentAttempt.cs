using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class PaymentAttempt
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Processing, Successful, Failed, Cancelled
        
        [Required]
        public decimal Amount { get; set; } = 0.00m;
        
        [StringLength(10)]
        public string Currency { get; set; } = "USD";
        
        [StringLength(50)]
        public string? PaymentMethod { get; set; }
        
        [StringLength(100)]
        public string? TransactionId { get; set; }
        
        [StringLength(100)]
        public string? PaymentGateway { get; set; }
        
        [StringLength(500)]
        public string? ErrorMessage { get; set; }
        
        [StringLength(100)]
        public string? ErrorCode { get; set; }
        
        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ProcessedAt { get; set; }
        
        public int RetryCount { get; set; } = 0;
        
        public DateTime? NextRetryAt { get; set; }
        
        // Foreign key
        public int BillingRecordId { get; set; }
        public virtual BillingRecord BillingRecord { get; set; } = null!;
    }
} 