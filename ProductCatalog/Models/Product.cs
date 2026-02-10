using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public double ProductPrice { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Foreign key
        [Required(ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        // Navigation property (nullable for EF Core)
        public Category? Category { get; set; }
    }
}
