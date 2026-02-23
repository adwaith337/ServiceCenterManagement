using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Discovery;
using ServiceCenterManagement.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscoveryController : ControllerBase
    {
        private readonly ServiceHubDbContext _context;

        public DiscoveryController(ServiceHubDbContext context)
        {
            _context = context;
        }

        [HttpGet("nearby")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetNearbyCentres(
            [FromQuery] double latitude, 
            [FromQuery] double longitude, 
            [FromQuery] double radiusKm = 10,
            [FromQuery] string? specialization = null)
        {
            // Simple geographic filtering using approximation for SQL Server without spatial types
            // 1 degree of latitude is ~111km. 
            var latDegreeKm = 111.0;
            var lonDegreeKm = 111.0 * Math.Cos(latitude * Math.PI / 180.0);

            var latDelta = radiusKm / latDegreeKm;
            var lonDelta = radiusKm / lonDegreeKm;

            var minLat = latitude - latDelta;
            var maxLat = latitude + latDelta;
            var minLon = longitude - lonDelta;
            var maxLon = longitude + lonDelta;

            var query = _context.ServiceCentreProfiles
                .Where(sc => sc.ApprovalStatus == ApprovalStatus.Approved)
                .Where(sc => sc.Latitude >= minLat && sc.Latitude <= maxLat &&
                             sc.Longitude >= minLon && sc.Longitude <= maxLon);

            if (!string.IsNullOrEmpty(specialization))
            {
                query = query.Where(sc => sc.Specializations.Contains(specialization));
            }

            var centres = await query.ToListAsync();

            // Calculate precise distances in memory
            var result = centres.Select(sc => new ServiceCentreDto
            {
                Id = sc.Id,
                BusinessName = sc.BusinessName,
                Latitude = sc.Latitude,
                Longitude = sc.Longitude,
                Specializations = sc.Specializations,
                Rating = sc.Rating,
                DistanceKm = CalculateHaversineDistance(latitude, longitude, sc.Latitude, sc.Longitude)
            })
            .Where(dto => dto.DistanceKm <= radiusKm)
            .OrderBy(dto => dto.DistanceKm)
            .ToList();

            return Ok(result);
        }

        private static double CalculateHaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var r = 6371; // Earth radius in km
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return r * c;
        }

        private static double ToRadians(double angle) => Math.PI * angle / 180.0;
    }
}
