using ServiceCenterManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Admin
{
    public class ApproveCentreDto
    {
        [Required]
        public ApprovalStatus Status { get; set; }

        [MaxLength(500)]
        public string? RejectionReason { get; set; }
    }
}
