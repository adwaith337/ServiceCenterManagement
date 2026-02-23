using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.ServiceRequests
{
    public class CreateServiceRequestDto
    {
        [Required]
        public Guid ServiceCentreId { get; set; }

        [Required]
        [MinLength(10)]
        public string IssueDescription { get; set; } = string.Empty;

        // Comma-separated image URLs, e.g. "https://cdn.example.com/img1.jpg,https://cdn.example.com/img2.jpg"
        public string IssueImagesUrls { get; set; } = string.Empty;

        public bool PickupRequired { get; set; }
        public bool DeliveryRequired { get; set; }

        public DateTime? PreferredSlot { get; set; }
    }
}
