using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class FORMULE
    {
        public int id { get; set; }
        public string libelle { get; set; }
        public int temps { get; set; }
        public bool carburant { get; set; }
    }
}
