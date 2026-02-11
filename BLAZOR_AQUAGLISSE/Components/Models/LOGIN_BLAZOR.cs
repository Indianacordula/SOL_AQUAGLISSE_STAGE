using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models;

public class LOGIN_BLAZOR
{
    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Le format de l'email est invalide")]
    public string email { get; set; }


    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    public string password { get; set; }

}
