using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.DTOs.Auth
{
    public class RefreshTokenRequest
    {
        public string Token { get; set; }          // Expired JWT
        public string RefreshToken { get; set; }   // Refresh token from client
    }
}
