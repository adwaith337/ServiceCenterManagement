using System.Collections.Generic;

namespace ServiceCenterManagement.DTOs.Auth
{
    public class AuthResultDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
