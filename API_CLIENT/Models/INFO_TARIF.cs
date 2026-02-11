using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class INFO_TARIF
    {
        public int id { get; set; }
        public int prix { get; set; }
        public int id_formule { get; set; }
        public int id_bateau { get; set; }
        public string libelle { get; set; }
        public bool carburant { get; set; }
        public string image_bateau { get; set; }
        public int place { get; set; }
        public decimal taille { get; set; }
        public string type { get; set; }
        public string nom { get; set; }
        public int temps { get; set; }
    }
}
