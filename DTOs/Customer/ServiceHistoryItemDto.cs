using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.DTOs.Customer
{
    public class ServiceHistoryItemDto
    {
        public Guid RequestId { get; set; }
        public string ServiceCentreName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public ServiceRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PreferredSlot { get; set; }
        public bool PickupRequired { get; set; }
        public bool DeliveryRequired { get; set; }
        public BillSummaryDto? Bill { get; set; }
    }

    public class BillSummaryDto
    {
        public Guid BillId { get; set; }
        public decimal ServiceCharges { get; set; }
        public decimal AccessoriesTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public string CustomerStatus { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
    }
}
