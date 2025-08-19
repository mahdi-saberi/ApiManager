using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiManager.Models
{
    public class ApiParameter
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Location { get; set; } = "Query"; // Query, Path, Header, Body, Form
        
        [Required]
        [StringLength(50)]
        public string DataType { get; set; } = "string"; // string, integer, number, boolean, array, object
        
        [StringLength(20)]
        public string? Format { get; set; } // date, date-time, email, uri, uuid, etc.
        
        public bool IsRequired { get; set; } = false;
        
        public bool IsDeprecated { get; set; } = false;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(500)]
        public string? Example { get; set; }
        
        // Validation rules
        public string? Pattern { get; set; } // Regex pattern
        
        public int? MinLength { get; set; }
        
        public int? MaxLength { get; set; }
        
        public decimal? Minimum { get; set; }
        
        public decimal? Maximum { get; set; }
        
        public bool ExclusiveMinimum { get; set; } = false;
        
        public bool ExclusiveMaximum { get; set; } = false;
        
        public int? MinItems { get; set; }
        
        public int? MaxItems { get; set; }
        
        public bool UniqueItems { get; set; } = false;
        
        // Default values
        public string? DefaultValue { get; set; }
        
        public string? EnumValues { get; set; } // JSON array string
        
        // Schema reference
        public string? SchemaRef { get; set; }
        
        public string? ItemsSchema { get; set; } // For array parameters
        
        // Security
        public bool IsSensitive { get; set; } = false;
        
        public bool IsEncrypted { get; set; } = false;
        
        // Documentation
        public string? Documentation { get; set; }
        
        public List<string> Tags { get; set; } = new();
        
        // Foreign key
        public int ApiEndpointId { get; set; }
        public virtual ApiEndpoint ApiEndpoint { get; set; } = null!;
    }
} 