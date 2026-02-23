using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Auth;
using ServiceCenterManagement.Entities;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ServiceHubDbContext _context;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            IJwtTokenService jwtTokenService,
            ServiceHubDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenService = jwtTokenService;
            _context = context;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            if (dto.Role != "Customer" && dto.Role != "ServiceCentre" && dto.Role != "Admin")
                throw new InvalidOperationException("Invalid Role. Role must be Customer, ServiceCentre, or Admin.");

            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("A user with this email already exists.");

            var user = new ApplicationUser { Email = dto.Email, UserName = dto.Email };
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));

            if (!await _roleManager.RoleExistsAsync(dto.Role))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(dto.Role));

            await _userManager.AddToRoleAsync(user, dto.Role);

            if (dto.Role == "Customer")
            {
                _context.CustomerProfiles.Add(new CustomerProfile
                {
                    ApplicationUserId = user.Id,
                    Name = dto.Name,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude
                });
            }
            else if (dto.Role == "ServiceCentre")
            {
                _context.ServiceCentreProfiles.Add(new ServiceCentreProfile
                {
                    ApplicationUserId = user.Id,
                    BusinessName = dto.Name,
                    OwnerName = dto.Name,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude
                });
            }

            await _context.SaveChangesAsync();

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtTokenService.GenerateToken(user, roles);
            var refreshToken = await CreateRefreshTokenAsync(user);

            return new AuthResultDto { AccessToken = accessToken, RefreshToken = refreshToken, Roles = roles };
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email)
                ?? throw new UnauthorizedAccessException("Invalid authentication credentials.");

            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new UnauthorizedAccessException("Invalid authentication credentials.");

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtTokenService.GenerateToken(user, roles);
            var refreshToken = await CreateRefreshTokenAsync(user);

            return new AuthResultDto { AccessToken = accessToken, RefreshToken = refreshToken, Roles = roles };
        }

        public async Task<VerifyOtpResultDto> VerifyOtpAsync(VerifyOtpDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return new VerifyOtpResultDto { Succeeded = false, Message = "User not found." };

            // Uses ASP.NET Core Identity's built-in TOTP provider (TotpSecurityStampBasedTokenProvider)
            // which has a 5-minute validity window by default.
            var isValid = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.EmailConfirmationTokenProvider,
                dto.Otp);

            if (!isValid)
                return new VerifyOtpResultDto { Succeeded = false, Message = "Invalid or expired OTP." };

            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            return new VerifyOtpResultDto { Succeeded = true, Message = "OTP verified successfully." };
        }

        public async Task<AuthResultDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var stored = await _context.RefreshTokens
                .Include(rt => rt.ApplicationUser)
                .FirstOrDefaultAsync(rt => rt.Token == dto.RefreshToken);

            if (stored == null || stored.IsRevoked || stored.ExpiresAt <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            stored.IsRevoked = true;
            await _context.SaveChangesAsync();

            var user = stored.ApplicationUser;
            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = _jwtTokenService.GenerateToken(user, roles);
            var newRefreshToken = await CreateRefreshTokenAsync(user);

            return new AuthResultDto { AccessToken = newAccessToken, RefreshToken = newRefreshToken, Roles = roles };
        }

        public async Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var stored = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
            if (stored != null && !stored.IsRevoked)
            {
                stored.IsRevoked = true;
                await _context.SaveChangesAsync();
            }
        }

        // ?? Helpers ????????????????????????????????????????????????????????????????

        private async Task<string> CreateRefreshTokenAsync(ApplicationUser user)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            _context.RefreshTokens.Add(new RefreshToken
            {
                ApplicationUserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            });
            await _context.SaveChangesAsync();
            return token;
        }
    }
}
