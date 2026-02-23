using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceCenterManagement.Entities
{
    public class Review
    {
        public Guid Id { get; set; }
        public Guid ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;
        public Guid CustomerId { get; set; }
        public CustomerProfile Customer { get; set; } = null!;
        public Guid ServiceCentreId { get; set; }
        public ServiceCentreProfile ServiceCentre { get; set; } = null!;

        [Range(1, 5)]
        public int StarRating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
