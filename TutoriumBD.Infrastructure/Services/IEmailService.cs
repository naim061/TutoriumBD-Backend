using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Infrastructure.Services
{
    public interface IEmailService
    {
        Task SendEmailVerificationAsync(string email, string token);
    }

}
