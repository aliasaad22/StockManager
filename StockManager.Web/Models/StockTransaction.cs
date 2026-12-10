
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class StockTransaction
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Type { get; set; } = string.Empty;

        [Range(1, 999999)]
        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ProductId { get; set; }

        public Product? Product { get; set; }
    }
}
