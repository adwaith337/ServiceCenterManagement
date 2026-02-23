using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.ServiceRequests
{
    public class AssignmentDecisionDto
    {
        [Required]
        public bool Accept { get; set; }
    }
}
