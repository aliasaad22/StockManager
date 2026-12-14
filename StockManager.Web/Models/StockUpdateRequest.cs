
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class StockUpdateRequest
    {
        [Required(ErrorMessage = "Het transactietype is verplicht.")]
        public string Type { get; set; } = string.Empty;

        [Range(1, 999999, ErrorMessage = "Het aantal moet minstens 1 zijn.")]
        public int Quantity { get; set; }
    }
}
