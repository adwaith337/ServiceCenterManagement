using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Admin
{
    public class SuspendUserDto
    {
        [Required]
        public bool Suspend { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }
    }
}
