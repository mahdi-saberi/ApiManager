using System.ComponentModel.DataAnnotations;

namespace ApiManager.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        [Required]
        public string OrderNumber { get; set; } = string.Empty;
        
        [Required]
        public string ProductOrTicketType { get; set; } = string.Empty;
        
        [Required]
        public string IBX { get; set; } = string.Empty;
        
        [Required]
        public string OrderingContact { get; set; } = string.Empty;
        
        [Required]
        public string Status { get; set; } = string.Empty;
        
        public string? CustomerReference { get; set; }
        
        public DateTime CreatedOn { get; set; }
        
        public DateTime? UpdatedOn { get; set; }
    }
}
