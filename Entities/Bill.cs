using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.Entities
{
    public class Bill
    {
        public Guid Id { get; set; }
        public Guid ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;
        public decimal ServiceCharges { get; set; }
        public string Accessories { get; set; } = string.Empty; 
        public decimal AccessoriesTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public BillCustomerStatus CustomerStatus { get; set; } = BillCustomerStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    }
}
