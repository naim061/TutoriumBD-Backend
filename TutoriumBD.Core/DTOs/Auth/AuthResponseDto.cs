using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Email { get; set; }
        public bool IsEmailVerified { get; set; }
        public string Token { get; set; }           // JWT
        public string? RefreshToken { get; set; }
    }

}
