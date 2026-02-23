using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty; // "Customer" or "ServiceCentre"
        
        [Required(ErrorMessage = "Name/BusinessName is required")]
        public string Name { get; set; } = string.Empty; 

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
