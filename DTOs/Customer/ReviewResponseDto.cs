using System;

namespace ServiceCenterManagement.DTOs.Customer
{
    public class ReviewResponseDto
    {
        public Guid ReviewId { get; set; }
        public Guid ServiceRequestId { get; set; }
        public int StarRating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
