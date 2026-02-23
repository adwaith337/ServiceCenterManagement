using ServiceCenterManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Billing
{
    public class CustomerBillDecisionDto
    {
        [Required]
        public BillCustomerStatus Decision { get; set; }
    }
}
