using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class PrenomForm
    {
        [Required(ErrorMessage = "Le prénom est requis")]
        [MinLength(2, ErrorMessage = "Le prénom doit contenir au moins 2 caractères")]
        [MaxLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s\-']+$",
            ErrorMessage = "Le prénom ne peut contenir que des lettres, espaces, tirets et apostrophes")]
        public string Prenom { get; set; } = string.Empty;
    }
}
