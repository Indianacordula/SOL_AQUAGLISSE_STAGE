using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class RefreshToken
    {
        public string Token { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime Expires { get; set; }
        public bool Enabled { get; set; }
        public string Email { get; set; }
    }

}
