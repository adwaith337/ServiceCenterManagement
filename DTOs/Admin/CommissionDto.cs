using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Admin
{
    public class CommissionDto
    {
        [Required]
        [Range(0, 100)]
        public decimal CommissionRate { get; set; }
    }
}
