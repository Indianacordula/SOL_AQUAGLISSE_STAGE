using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class TARIF
    {
        public int Id { get; set; }
        public int Prix { get; set; }
        public int Id_formule { get; set; }
        public int Id_bateau { get; set; }
    }
}
