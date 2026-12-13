
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class StockTransactionViewModel
    {
        [Required(ErrorMessage = "Selecteer een product.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Selecteer een type transactie.")]
        public string Type { get; set; } = string.Empty;

        [Range(1, 999999, ErrorMessage = "Het aantal moet minstens 1 zijn.")]
        public int Quantity { get; set; }
    }
}
