using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class MODIF_PASSWORD_BLAZOR
    {
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string ancienPassword {  get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères")]
        [MaxLength(64, ErrorMessage = "Le mot de passe ne peut pas dépasser 64 caractères")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$",
        ErrorMessage = "Le mot de passe doit contenir au moins une majuscule, une minuscule et un chiffre")]


        public string  nouveauPassword { get; set; }
    }
}
