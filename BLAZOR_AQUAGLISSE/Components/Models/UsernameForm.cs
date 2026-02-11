using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class UsernameForm
    {
        [Required(ErrorMessage = "Le username est requis")]
        [MinLength(3, ErrorMessage = "Le username doit contenir au moins 3 caractères")]
        [MaxLength(50, ErrorMessage = "Le username ne peut pas dépasser 50 caractères")]
        public string Username { get; set; } = string.Empty;
    }
}
