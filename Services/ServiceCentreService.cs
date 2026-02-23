using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.ServiceCentre;
using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public class ServiceCentreService : IServiceCentreService
    {
        private readonly ServiceHubDbContext _context;

        public ServiceCentreService(ServiceHubDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceCentreProfileResponseDto> UpdateProfileAsync(
            Guid centreId, Guid requestingUserId, UpdateServiceCentreProfileDto dto)
        {
            var centre = await _context.ServiceCentreProfiles.FindAsync(centreId)
                ?? throw new KeyNotFoundException("Service centre not found.");

            if (centre.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to update this profile.");

            centre.BusinessName = dto.BusinessName;
            centre.OwnerName = dto.OwnerName;
            centre.Latitude = dto.Latitude;
            centre.Longitude = dto.Longitude;
            centre.Specializations = dto.Specializations;

            await _context.SaveChangesAsync();

            return MapToProfileResponse(centre);
        }

        public async Task<ServiceCentreDashboardDetailDto> GetDashboardAsync(
            Guid centreId, Guid requestingUserId, bool isAdmin)
        {
            var centre = await _context.ServiceCentreProfiles
                .AsNoTracking()
                .Include(sc => sc.ServiceRequests)
                    .ThenInclude(sr => sr.Customer)
                .Include(sc => sc.ServiceRequests)
                    .ThenInclude(sr => sr.Bill)
                .FirstOrDefaultAsync(sc => sc.Id == centreId)
                ?? throw new KeyNotFoundException("Service centre not found.");

            if (!isAdmin && centre.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to view this dashboard.");

            var requests = centre.ServiceRequests.ToList();

            return new ServiceCentreDashboardDetailDto
            {
                ProfileId = centre.Id,
                BusinessName = centre.BusinessName,
                ApprovalStatus = centre.ApprovalStatus,
                Rating = centre.Rating,
                ActiveJobsCount = requests.Count(r =>
                    r.Status == ServiceRequestStatus.Accepted ||
                    r.Status == ServiceRequestStatus.InProgress),
                CompletedJobsCount = requests.Count(r => r.Status == ServiceRequestStatus.Completed),
                TotalEarnings = requests
                    .Where(r => r.Bill?.PaymentStatus == PaymentStatus.Paid)
                    .Sum(r => r.Bill!.GrandTotal),
                RecentRequests = requests
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(10)
                    .Select(r => MapToRequestItem(r))
                    .ToList()
            };
        }

        public async Task<IEnumerable<ServiceCentreRequestItemDto>> GetRequestsAsync(
            Guid centreId, Guid requestingUserId, bool isAdmin)
        {
            var centre = await _context.ServiceCentreProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(sc => sc.Id == centreId)
                ?? throw new KeyNotFoundException("Service centre not found.");

            if (!isAdmin && centre.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to view these requests.");

            var requests = await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Customer)
                .Where(sr => sr.ServiceCentreId == centreId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();

            return requests.Select(MapToRequestItem);
        }

        // ?? Helpers ????????????????????????????????????????????????????????????????

        private static ServiceCentreProfileResponseDto MapToProfileResponse(Entities.ServiceCentreProfile centre) =>
            new()
            {
                Id = centre.Id,
                BusinessName = centre.BusinessName,
                OwnerName = centre.OwnerName,
                Latitude = centre.Latitude,
                Longitude = centre.Longitude,
                Specializations = centre.Specializations,
                ApprovalStatus = centre.ApprovalStatus,
                Rating = centre.Rating,
                CommissionRate = centre.CommissionRate
            };

        private static ServiceCentreRequestItemDto MapToRequestItem(Entities.ServiceRequest sr) =>
            new()
            {
                RequestId = sr.Id,
                CustomerName = sr.Customer.Name,
                IssueDescription = sr.IssueDescription,
                Status = sr.Status,
                PickupRequired = sr.PickupRequired,
                DeliveryRequired = sr.DeliveryRequired,
                PreferredSlot = sr.PreferredSlot,
                CreatedAt = sr.CreatedAt
            };
    }
}
