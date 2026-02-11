using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class DEMANDE_RESERVATION_BLAZOR
    {

        [Required]
        public DateTime Date_reservation { get; set; } = DateTime.Now;

        [Required]
        public DateTime Fin_reservation { get; set; }

        public Guid Id_utilisateur { get; set; }


        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Le tarif est obligatoire.")]
        public int Id_tarif { get; set; }

    }
}
