using System.ComponentModel.DataAnnotations;

namespace BLAZOR_AQUAGLISSE.Components.Models
{
    public class TARIF_BLAZOR
    {
        [Required(ErrorMessage = "Le prix est obligatoire")]
        public int? Prix { get; set; }

        [Required(ErrorMessage = "Choisis un bâteau")]
        public int? Id_bateau { get; set; }

        [Required(ErrorMessage = "Choisis une formule")]
        public int? Id_formule { get; set; }
    }
}
