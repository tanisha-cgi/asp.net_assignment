using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementAPI.Models
{
    /// <summary>Represents a product in the e-commerce catalogue.</summary>
    public class Product
    {
        /// <summary>Unique identifier for the product.</summary>
        public int Id { get; set; }

        /// <summary>Display name of the product.</summary>
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(200, ErrorMessage = "Name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Category the product belongs to (e.g. Electronics, Clothing).</summary>
        [Required(ErrorMessage = "Category is required.")]
        [MaxLength(100, ErrorMessage = "Category cannot exceed 100 characters.")]
        public string Category { get; set; } = string.Empty;

        /// <summary>Selling price. Must be greater than 0.</summary>
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        /// <summary>Available units in stock. Must be 0 or more.</summary>
        [Range(0, int.MaxValue, ErrorMessage = "Stock must be 0 or greater.")]
        public int Stock { get; set; }

        /// <summary>UTC timestamp when the product was first created.</summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>UTC timestamp of the most recent update.</summary>
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
    }
}
