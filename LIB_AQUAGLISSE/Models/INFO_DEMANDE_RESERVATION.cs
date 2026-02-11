using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class INFO_DEMANDE_RESERVATION
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public DateTime Debut_reservation { get; set; }
        public DateTime Fin_reservation { get; set; }
        public string Image {  get; set; }
        public string Statut { get; set; }
        public int Prix { get; set; }
        public string Email { get; set; }
        public string Numero { get; set; }
        public string Photo_permis {  get; set; }
        public string Nom_bateau { get; set; }
        public string Formule { get; set; }
    }
}
