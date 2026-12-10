
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "De productnaam is verplicht.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0, 999999)]
        public decimal Price { get; set; }

        [Range(0, 999999)]
        public int Quantity { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
