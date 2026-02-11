using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class UTILISATEUR
    {
        public Guid Guid { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }    

        public byte[] Hash { get; set; }

        public byte[] Sel {  get; set; }

        public bool Role {  get; set; }

        public string Nom { get; set; }
        public string Prenom { get; set; }

        public string Numero { get; set; }
        public bool Enabled { get; set; }
    }
}
