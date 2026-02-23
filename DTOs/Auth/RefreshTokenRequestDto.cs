using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Auth
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
