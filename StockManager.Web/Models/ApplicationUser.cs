using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StockManager.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "De voornaam is verplicht.")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "De achternaam is verplicht.")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
    }
}