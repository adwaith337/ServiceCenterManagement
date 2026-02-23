using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.DTOs.Customer
{
    public class CreateReviewDto
    {
        [Required]
        public Guid ServiceRequestId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Star rating must be between 1 and 5.")]
        public int StarRating { get; set; }

        [MaxLength(1000)]
        public string ReviewText { get; set; } = string.Empty;
    }
}
