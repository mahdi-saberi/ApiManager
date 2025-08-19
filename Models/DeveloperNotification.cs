using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class DeveloperNotification
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Type { get; set; } = "Info"; // Info, Warning, Error, Success, Alert
        
        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Normal"; // Low, Normal, High, Critical
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Unread"; // Unread, Read, Archived, Deleted
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReadAt { get; set; }
        
        public DateTime? ExpiresAt { get; set; }
        
        // Delivery
        public bool IsEmailSent { get; set; } = false;
        
        public DateTime? EmailSentAt { get; set; }
        
        public bool IsSmsSent { get; set; } = false;
        
        public DateTime? SmsSentAt { get; set; }
        
        public bool IsPushSent { get; set; } = false;
        
        public DateTime? PushSentAt { get; set; }
        
        // Categories
        [StringLength(50)]
        public string? Category { get; set; } // Billing, Usage, Security, Maintenance, Feature
        
        public List<string> Tags { get; set; } = new();
        
        // Actions
        public string? ActionUrl { get; set; }
        
        [StringLength(100)]
        public string? ActionText { get; set; }
        
        // Foreign key
        public int DeveloperId { get; set; }
        public virtual Developer Developer { get; set; } = null!;
    }
} 