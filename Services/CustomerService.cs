using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Customer;
using ServiceCenterManagement.DTOs.Discovery;
using ServiceCenterManagement.Entities;
using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ServiceHubDbContext _context;

        public CustomerService(ServiceHubDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateLocationAsync(Guid customerId, Guid requestingUserId, UpdateLocationDto dto)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId)
                ?? throw new KeyNotFoundException("Customer profile not found.");

            if (customer.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to update this profile.");

            customer.Latitude = dto.Latitude;
            customer.Longitude = dto.Longitude;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ServiceCentreDto>> GetNearbyCentresAsync(
            double latitude, double longitude, double radiusKm,
            string? specialization, decimal? minRating)
        {
            var latDelta = radiusKm / 111.0;
            var lonDelta = radiusKm / (111.0 * Math.Cos(latitude * Math.PI / 180.0));

            var query = _context.ServiceCentreProfiles
                .Where(sc => sc.ApprovalStatus == ApprovalStatus.Approved)
                .Where(sc => sc.Latitude >= latitude - latDelta && sc.Latitude <= latitude + latDelta &&
                             sc.Longitude >= longitude - lonDelta && sc.Longitude <= longitude + lonDelta);

            if (!string.IsNullOrWhiteSpace(specialization))
                query = query.Where(sc => sc.Specializations.Contains(specialization));

            if (minRating.HasValue)
                query = query.Where(sc => sc.Rating >= minRating.Value);

            var centres = await query.ToListAsync();

            return centres
                .Select(sc => new ServiceCentreDto
                {
                    Id = sc.Id,
                    BusinessName = sc.BusinessName,
                    Latitude = sc.Latitude,
                    Longitude = sc.Longitude,
                    Specializations = sc.Specializations,
                    Rating = sc.Rating,
                    DistanceKm = HaversineDistance(latitude, longitude, sc.Latitude, sc.Longitude)
                })
                .Where(dto => dto.DistanceKm <= radiusKm)
                .OrderBy(dto => dto.DistanceKm);
        }

        public async Task<IEnumerable<ServiceHistoryItemDto>> GetServiceHistoryAsync(
            Guid customerId, Guid requestingUserId, bool isAdmin)
        {
            var customer = await _context.CustomerProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == customerId)
                ?? throw new KeyNotFoundException("Customer profile not found.");

            if (!isAdmin && customer.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to view this history.");

            var requests = await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.ServiceCentre)
                .Include(sr => sr.Bill)
                .Where(sr => sr.CustomerId == customerId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();

            return requests.Select(sr => new ServiceHistoryItemDto
            {
                RequestId = sr.Id,
                ServiceCentreName = sr.ServiceCentre.BusinessName,
                IssueDescription = sr.IssueDescription,
                Status = sr.Status,
                CreatedAt = sr.CreatedAt,
                PreferredSlot = sr.PreferredSlot,
                PickupRequired = sr.PickupRequired,
                DeliveryRequired = sr.DeliveryRequired,
                Bill = sr.Bill == null ? null : new BillSummaryDto
                {
                    BillId = sr.Bill.Id,
                    ServiceCharges = sr.Bill.ServiceCharges,
                    AccessoriesTotal = sr.Bill.AccessoriesTotal,
                    GrandTotal = sr.Bill.GrandTotal,
                    CustomerStatus = sr.Bill.CustomerStatus.ToString(),
                    PaymentStatus = sr.Bill.PaymentStatus.ToString()
                }
            });
        }

        public async Task<ReviewResponseDto> PostReviewAsync(
            Guid customerId, Guid requestingUserId, CreateReviewDto dto)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId)
                ?? throw new KeyNotFoundException("Customer profile not found.");

            if (customer.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to post a review for this profile.");

            var serviceRequest = await _context.ServiceRequests
                .Include(sr => sr.Review)
                .FirstOrDefaultAsync(sr => sr.Id == dto.ServiceRequestId && sr.CustomerId == customerId)
                ?? throw new KeyNotFoundException("Service request not found or does not belong to this customer.");

            if (serviceRequest.Status != ServiceRequestStatus.Completed)
                throw new InvalidOperationException("Reviews can only be posted for completed service requests.");

            if (serviceRequest.Review != null)
                throw new InvalidOperationException("A review has already been submitted for this service request.");

            var review = new Review
            {
                ServiceRequestId = serviceRequest.Id,
                CustomerId = customerId,
                ServiceCentreId = serviceRequest.ServiceCentreId,
                StarRating = dto.StarRating,
                ReviewText = dto.ReviewText
            };

            _context.Reviews.Add(review);

            // Recompute the service centre's average rating
            var centre = await _context.ServiceCentreProfiles
                .Include(sc => sc.Reviews)
                .FirstAsync(sc => sc.Id == serviceRequest.ServiceCentreId);

            var allRatings = centre.Reviews.Select(r => r.StarRating).ToList();
            allRatings.Add(dto.StarRating);
            centre.Rating = (decimal)allRatings.Average();

            await _context.SaveChangesAsync();

            return new ReviewResponseDto
            {
                ReviewId = review.Id,
                ServiceRequestId = review.ServiceRequestId,
                StarRating = review.StarRating,
                ReviewText = review.ReviewText,
                CreatedAt = review.CreatedAt
            };
        }

        // ?? Helpers ????????????????????????????????????????????????????????????????

        private static double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            var dLat = ToRad(lat2 - lat1);
            var dLon = ToRad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double ToRad(double deg) => deg * Math.PI / 180.0;
    }
}
