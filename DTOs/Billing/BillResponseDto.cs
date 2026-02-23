using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;

namespace ServiceCenterManagement.DTOs.Billing
{
    public class BillResponseDto
    {
        public Guid BillId { get; set; }
        public Guid ServiceRequestId { get; set; }
        public decimal ServiceCharges { get; set; }
        public IList<AccessoryLineItemDto> Accessories { get; set; } = new List<AccessoryLineItemDto>();
        public decimal AccessoriesTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public BillCustomerStatus CustomerStatus { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
    }
}
