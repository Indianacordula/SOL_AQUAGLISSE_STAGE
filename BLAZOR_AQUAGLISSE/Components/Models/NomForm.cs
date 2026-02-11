using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class NomForm
    {
        [Required(ErrorMessage = "Le nom est requis")]
        [MinLength(2, ErrorMessage = "Le nom doit contenir au moins 2 caractères")]
        [MaxLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s\-']+$",
            ErrorMessage = "Le nom ne peut contenir que des lettres, espaces, tirets et apostrophes")]
        public string Nom { get; set; } = string.Empty;
    }
}
