using ServiceCenterManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Admin
{
    public class ApprovalDto
    {
        [Required]
        public ApprovalStatus Status { get; set; }
    }
}
