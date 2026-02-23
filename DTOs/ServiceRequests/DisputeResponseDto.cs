using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.DTOs.ServiceRequests
{
    public class DisputeResponseDto
    {
        public Guid DisputeId { get; set; }
        public Guid ServiceRequestId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DisputeStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
