using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models;

public class INSCRIPTION_BLAZOR
{
    [Required(ErrorMessage = "Le username d'utilisateur est obligatoire")]
    [MinLength(3, ErrorMessage = "Le nom d'utilisateur doit contenir au moins 3 caractères")]
    [MaxLength(30, ErrorMessage = "Le nom d'utilisateur ne peut pas dépasser 30 caractères")]
    [RegularExpression(@"^[a-zA-Z0-9._-]+$",
        ErrorMessage = "Le nom d'utilisateur ne doit contenir que des lettres, chiffres, points, tirets ou underscores")]
    public string username { get; set; }

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères")]
    [MaxLength(64, ErrorMessage = "Le mot de passe ne peut pas dépasser 64 caractères")]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$",
        ErrorMessage = "Le mot de passe doit contenir au moins une majuscule, une minuscule et un chiffre")]
    public string password { get; set; }

    [Required(ErrorMessage = "La confirmation est obligatoire")]
    [Compare("password", ErrorMessage = "Les mots de passe ne correspondent pas")]
    public string confirme_password { get; set; }

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    [MaxLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères")]
    public string email { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [MaxLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\- ]+$", ErrorMessage = "Le nom contient des caractères invalides")]
    public string nom { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    [MaxLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\- ]+$", ErrorMessage = "Le prénom contient des caractères invalides")]
    public string prenom { get; set; }

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
    [MaxLength(20, ErrorMessage = "Le numéro de téléphone est trop long")]
    [RegularExpression(@"^(0|\+33)[1-9](\d{2}){4}$",
        ErrorMessage = "Numéro invalide. Format accepté : 06 12 34 56 78 ou +33612345678")]
    public string numero { get; set; }

    [MaxLength(255, ErrorMessage = "Le nom du fichier est trop long")]
    public string photo_permis { get; set; }
}
