using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.DTOs.Auth;

namespace TutoriumBD.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        Task<bool> VerifyEmailAsync(string token);
        //for refresh token
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequest request);
        Task RevokeRefreshTokenAsync(string email);
    }
}
