using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Billing
{
    public class GenerateBillDto
    {
        [Required]
        public Guid ServiceRequestId { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Service charges must be non-negative.")]
        public decimal ServiceCharges { get; set; }

        public IList<AccessoryLineItemDto> Accessories { get; set; } = new List<AccessoryLineItemDto>();
    }
}
