using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class AJOUTE_USER
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Numero { get; set; }

        public string Photos_permis {  get; set; }
    }
}
