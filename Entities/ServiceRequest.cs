using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.Entities
{
    public class ServiceRequest
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public CustomerProfile Customer { get; set; } = null!;
        public Guid ServiceCentreId { get; set; }
        public ServiceCentreProfile ServiceCentre { get; set; } = null!;
        public string IssueDescription { get; set; } = string.Empty;
        public string IssueImages { get; set; } = string.Empty; 
        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Requested;
        public bool PickupRequired { get; set; }
        public bool DeliveryRequired { get; set; }
        public DateTime? PreferredSlot { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Bill? Bill { get; set; }
        public Review? Review { get; set; }
        public Dispute? Dispute { get; set; }
    }
}
