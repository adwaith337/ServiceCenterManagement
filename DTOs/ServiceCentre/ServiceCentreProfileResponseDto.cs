using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.DTOs.ServiceCentre
{
    public class ServiceCentreProfileResponseDto
    {
        public Guid Id { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Specializations { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
        public decimal Rating { get; set; }
        public decimal CommissionRate { get; set; }
    }
}
