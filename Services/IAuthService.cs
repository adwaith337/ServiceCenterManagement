using ServiceCenterManagement.DTOs.Auth;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto dto);
        Task<AuthResultDto> LoginAsync(LoginDto dto);
        Task<VerifyOtpResultDto> VerifyOtpAsync(VerifyOtpDto dto);
        Task<AuthResultDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
        Task RevokeRefreshTokenAsync(string refreshToken);
    }
}
