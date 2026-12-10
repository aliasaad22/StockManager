
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "De categorienaam is verplicht.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
