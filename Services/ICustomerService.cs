using ServiceCenterManagement.DTOs.Customer;
using ServiceCenterManagement.DTOs.Discovery;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public interface ICustomerService
    {
        Task<bool> UpdateLocationAsync(Guid customerId, Guid requestingUserId, UpdateLocationDto dto);
        Task<IEnumerable<ServiceCentreDto>> GetNearbyCentresAsync(double latitude, double longitude, double radiusKm, string? specialization, decimal? minRating);
        Task<IEnumerable<ServiceHistoryItemDto>> GetServiceHistoryAsync(Guid customerId, Guid requestingUserId, bool isAdmin);
        Task<ReviewResponseDto> PostReviewAsync(Guid customerId, Guid requestingUserId, CreateReviewDto dto);
    }
}
