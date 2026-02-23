using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.Entities
{
    public class Dispute
    {
        public Guid Id { get; set; }
        public Guid ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;
        public Guid RaisedByCustomerId { get; set; }
        public CustomerProfile RaisedByCustomer { get; set; } = null!;
        public string Reason { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DisputeStatus Status { get; set; } = DisputeStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
