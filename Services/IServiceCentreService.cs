using ServiceCenterManagement.DTOs.ServiceCentre;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public interface IServiceCentreService
    {
        Task<ServiceCentreProfileResponseDto> UpdateProfileAsync(Guid centreId, Guid requestingUserId, UpdateServiceCentreProfileDto dto);
        Task<ServiceCentreDashboardDetailDto> GetDashboardAsync(Guid centreId, Guid requestingUserId, bool isAdmin);
        Task<IEnumerable<ServiceCentreRequestItemDto>> GetRequestsAsync(Guid centreId, Guid requestingUserId, bool isAdmin);
    }
}
