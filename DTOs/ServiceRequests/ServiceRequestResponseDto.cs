using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.DTOs.ServiceRequests
{
    public class ServiceRequestResponseDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public Guid ServiceCentreId { get; set; }
        public string ServiceCentreName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public string IssueImages { get; set; } = string.Empty;
        public ServiceRequestStatus Status { get; set; }
        public bool PickupRequired { get; set; }
        public bool DeliveryRequired { get; set; }
        public DateTime? PreferredSlot { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
