using System;
using System.Collections.Generic;
using System.Text;

namespace API_CLIENT.Models
{
    public class AuthResponse
    {
        public string accessToken { get; set; }

        public string refreshToken { get; set; }
    }
}
