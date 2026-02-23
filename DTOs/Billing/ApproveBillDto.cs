using ServiceCenterManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Billing
{
    public class ApproveBillDto
    {
        [Required]
        public BillCustomerStatus Status { get; set; }
    }
}
