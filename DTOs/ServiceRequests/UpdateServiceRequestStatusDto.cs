using ServiceCenterManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.ServiceRequests
{
    public class UpdateServiceRequestStatusDto
    {
        [Required]
        public ServiceRequestStatus Status { get; set; }
    }
}
