using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class AJOUTE_USER
    {
        public string username { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public string numero { get; set; }

        public string photos_permis { get; set; }
    }
}
