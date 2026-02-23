using Microsoft.AspNetCore.Identity;
using System;

namespace ServiceCenterManagement.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public CustomerProfile? CustomerProfile { get; set; }
        public ServiceCentreProfile? ServiceCentreProfile { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
