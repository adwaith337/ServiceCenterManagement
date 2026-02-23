using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.DTOs.ServiceCentre
{
    public class ServiceCentreRequestItemDto
    {
        public Guid RequestId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public ServiceRequestStatus Status { get; set; }
        public bool PickupRequired { get; set; }
        public bool DeliveryRequired { get; set; }
        public DateTime? PreferredSlot { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
