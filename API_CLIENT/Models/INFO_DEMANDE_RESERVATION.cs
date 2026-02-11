using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class INFO_DEMANDE_RESERVATION
    {
        public int id { get; set; }
        public Guid guid { get; set; }
        public DateTime debut_reservation { get; set; }
        public DateTime fin_reservation { get; set; }
        public string statut { get; set; }
        public int prix { get; set; }
        public string email { get; set; }
        public string numero { get; set; }
        public string photo_permis { get; set; }
        public string nom_bateau { get; set; }
        public string image {  get; set; }
        public string formule { get; set; }
    }
}
