using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.Entities;

namespace TutoriumBD.Infrastructure.Services
{
    public interface IJwtService
    {
        string GenerateJwtToken(User user);
        string GenerateEmailVerificationToken(User user);
        string ValidateEmailVerificationToken(string token);
    }
}
