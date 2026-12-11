
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Voornaam is verplicht.")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Achternaam is verplicht.")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mailadres is verplicht.")]
        [EmailAddress(ErrorMessage = "Vul een geldig e-mailadres in.")]
        public string Email { get; set; } = string.Empty;
    }
}
