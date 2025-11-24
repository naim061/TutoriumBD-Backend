using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        public Task SendEmailVerificationAsync(string email, string token)
        {
            // Generate verification link
            string link = $"https://yourdomain.com/api/auth/verify-email?token={token}";
            Console.WriteLine($"Send email to {email} with link: {link}");
            return Task.CompletedTask;
        }
    }

}
