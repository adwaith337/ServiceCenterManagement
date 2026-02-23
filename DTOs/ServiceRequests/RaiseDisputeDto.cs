using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.ServiceRequests
{
    public class RaiseDisputeDto
    {
        [Required]
        [MaxLength(200)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;
    }
}
