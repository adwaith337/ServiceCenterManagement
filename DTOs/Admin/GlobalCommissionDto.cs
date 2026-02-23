using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Admin
{
    public class GlobalCommissionDto
    {
        [Required]
        [Range(0, 100, ErrorMessage = "Commission rate must be between 0 and 100.")]
        public decimal DefaultCommissionRate { get; set; }
    }
}
