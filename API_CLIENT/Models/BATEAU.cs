using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class BATEAU
    {
        public int id { get; set; }
        public string nom { get; set; }
        public decimal taille { get; set; }
        public string type { get; set; }
        public int place { get; set; }
        public string image { get; set; }
    }
}
