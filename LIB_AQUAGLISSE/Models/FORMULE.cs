using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class FORMULE
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public int Temps { get; set; }
        public bool Carburant { get; set; }

    }
}
