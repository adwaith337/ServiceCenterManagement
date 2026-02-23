using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;

namespace ServiceCenterManagement.Entities
{
    public class ServiceCentreProfile
    {
        public Guid Id { get; set; }
        public Guid ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; } = null!;
        public string BusinessName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Specializations { get; set; } = string.Empty; 
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
        public decimal Rating { get; set; }
        public decimal CommissionRate { get; set; }

        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
