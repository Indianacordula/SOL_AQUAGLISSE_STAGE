using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class DEMANDE_RESERVATION
    {
        public int Id { get; set; }
        public string Statut { get; set; }
        public DateTime Debut_reservation { get; set; }
        public DateTime Fin_reservation { get; set; }
        public Guid Id_utilisateur { get; set; }
        public int Id_tarif { get; set; } 
    }
}
