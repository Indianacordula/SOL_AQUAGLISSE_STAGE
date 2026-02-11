using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class EmailForm
    {
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        [MaxLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères")]
        public string Email { get; set; } = string.Empty;
    }
}
