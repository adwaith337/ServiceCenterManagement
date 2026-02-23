using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceCenterManagement.DTOs.Auth;
using ServiceCenterManagement.Entities;
using ServiceCenterManagement.Services;
using System;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthController(IAuthService authService, UserManager<ApplicationUser> userManager)
        {
            _authService = authService;
            _userManager = userManager;
        }

        /// <summary>POST /api/auth/register — Register a new Customer or ServiceCentre.</summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _authService.RegisterAsync(dto);

                // After registration, generate an OTP so the user can verify their email
                var user = await _userManager.FindByEmailAsync(dto.Email);
                var otp = await _userManager.GenerateTwoFactorTokenAsync(
                    user!,
                    _userManager.Options.Tokens.EmailConfirmationTokenProvider);

                // In production: send `otp` via email/SMS. Returned here for development convenience.
                return Ok(new
                {
                    Message = "Registration successful. Please verify your OTP.",
                    result.AccessToken,
                    result.RefreshToken,
                    result.Roles,
                    Otp = otp   // Remove from response and deliver via email in production
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        /// <summary>POST /api/auth/login — Authenticate and return JWT + Refresh Token.</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        /// <summary>POST /api/auth/verify-otp — Verify a TOTP with a 5-minute expiry window.</summary>
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.VerifyOtpAsync(dto);
            if (!result.Succeeded)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        /// <summary>POST /api/auth/refresh-token — Exchange a valid refresh token for a new token pair.</summary>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _authService.RefreshTokenAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        /// <summary>POST /api/auth/revoke-token — Invalidate a refresh token (logout).</summary>
        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _authService.RevokeRefreshTokenAsync(dto.RefreshToken);
            return Ok(new { Message = "Token revoked successfully." });
        }
    }
}
