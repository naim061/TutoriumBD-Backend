using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TutoriumBD.Core.DTOs.Auth;
using TutoriumBD.Core.Wrappers;
using TutoriumBD.Services.Interfaces;

namespace TutoriumBD.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // -------------------- Register --------------------
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var response = await _authService.RegisterAsync(request);

            return Ok(ApiResponse.Ok(response, "Registration successful"));
        }

        // -------------------- Login --------------------
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);

            return Ok(ApiResponse.Ok(response, "Login successful"));
        }

        // -------------------- Verify Email --------------------
        [HttpGet("verify-email")]
        [AllowAnonymous] // public, since user clicks link in email
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            await _authService.VerifyEmailAsync(token);

            return Ok(ApiResponse.Ok(null, "Email verified successfully"));
        }

        // -------------------- Refresh Token --------------------
        [HttpPost("refresh-token")]
        [AllowAnonymous] // client sends expired token + refresh token
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var response = await _authService.RefreshTokenAsync(request);
            return Ok(ApiResponse.Ok(response, "Token refreshed successfully"));
        }

        // -------------------- Logout (optional) --------------------
        // If you want to support logout, you can add an endpoint to invalidate refresh tokens.
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var email = User.Identity?.Name;
            if (email == null)
                return BadRequest(ApiResponse.Fail("Invalid user"));

            await _authService.RevokeRefreshTokenAsync(email); // Implement this in AuthService
            return Ok(ApiResponse.Ok(null, "Logged out successfully"));
        }
    }
}
