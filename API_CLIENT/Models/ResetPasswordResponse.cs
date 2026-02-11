using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class ResetPasswordResponse
    {
        public bool success { get; set; }
        public string resetLink { get; set; }
    }

}
