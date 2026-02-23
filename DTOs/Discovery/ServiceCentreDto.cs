using System;

namespace ServiceCenterManagement.DTOs.Discovery
{
    public class ServiceCentreDto
    {
        public Guid Id { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Specializations { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public double DistanceKm { get; set; }
    }
}
