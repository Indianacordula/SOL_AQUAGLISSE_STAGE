using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class UTILISATEUR_DTO
    {
        public Guid guid { get; set; }
        public string username { get; set; }
        public bool role { get; set; }
        public string numero { get; set; }
        public string email { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public bool enabled {  get; set; }
    }
}
