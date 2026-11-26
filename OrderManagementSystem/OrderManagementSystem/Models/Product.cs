using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagementSystem.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Range(
            typeof(decimal), 
            "0.01", 
            "999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Price must be greater than zero.")]
        [Precision(18, 2)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Stock cannot be negative.")]
        public int StockQuantity { get; set; }

        [NotMapped]
        public bool IsAvailable => StockQuantity > 0;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(80)]
        public string Category { get; set; } = string.Empty;
    }
}
