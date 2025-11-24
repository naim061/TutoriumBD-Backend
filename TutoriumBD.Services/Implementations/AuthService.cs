using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TutoriumBD.Core.DTOs.Auth;
using TutoriumBD.Core.Entities;
using TutoriumBD.Core.Exceptions;
using TutoriumBD.Core.Interfaces;
using TutoriumBD.Infrastructure.Services;
using TutoriumBD.Services.Interfaces;

namespace TutoriumBD.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IJwtService jwtService, IEmailService emailService, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
                throw new ConflictException("Email already exists.");

            CreatePasswordHash(request.Password, out string passwordHash, out string passwordSalt);

            var user = new User
            {
                Email = request.Email,
                Name = request.Name,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                IsEmailVerified = false
            };

            await _userRepository.AddUserAsync(user);

            var token = _jwtService.GenerateEmailVerificationToken(user);
            await _emailService.SendEmailVerificationAsync(user.Email, token);

            return new AuthResponseDto
            {
                Email = user.Email,
                IsEmailVerified = user.IsEmailVerified,
                Token = ""
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email)
                ?? throw new UnauthorizedException("Invalid credentials.");

            if (!VerifyPasswordHash(request.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedException("Invalid credentials.");

            var token = _jwtService.GenerateJwtToken(user);

            // Generate and store refresh token
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // valid 7 days
            await _userRepository.UpdateUserAsync(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                IsEmailVerified = user.IsEmailVerified,
                Token = token,
                RefreshToken = refreshToken
            };
        }


        public async Task<bool> VerifyEmailAsync(string token)
        {
            var email = _jwtService.ValidateEmailVerificationToken(token)
                ?? throw new BadRequestException("Invalid token.");

            var user = await _userRepository.GetByEmailAsync(email)
                ?? throw new NotFoundException("User not found.");

            user.IsEmailVerified = true;
            await _userRepository.UpdateUserAsync(user);

            return true;
        }

        private void CreatePasswordHash(string password, out string hash, out string salt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512();
            salt = Convert.ToBase64String(hmac.Key);
            hash = Convert.ToBase64String(hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)));
        }

        private bool VerifyPasswordHash(string password, string storedHash, string storedSalt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512(Convert.FromBase64String(storedSalt));
            var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(computedHash) == storedHash;
        }

        //for refresh token
        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var principal = GetPrincipalFromExpiredToken(request.Token);
            var email = principal.Identity.Name;

            var user = await _userRepository.GetByEmailAsync(email)
                ?? throw new UnauthorizedException("User not found.");

            if (user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new UnauthorizedException("Invalid or expired refresh token.");

            var newJwtToken = _jwtService.GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateUserAsync(user);

            return new AuthResponseDto
            {
                Email = user.Email,
                IsEmailVerified = user.IsEmailVerified,
                Token = newJwtToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task RevokeRefreshTokenAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email)
                ?? throw new NotFoundException("User not found.");

            // Invalidate refresh token
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            await _userRepository.UpdateUserAsync(user);
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!) // Use injected IConfiguration
                ),
                ValidateLifetime = false, // Ignore expiration
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidAudience = _configuration["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtToken ||
                !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");

            return principal;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
