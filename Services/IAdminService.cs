using ServiceCenterManagement.DTOs.Admin;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public interface IAdminService
    {
        Task<IEnumerable<PendingCentreDto>> GetPendingCentresAsync();
        Task ApproveCentreAsync(Guid centreId, ApproveCentreDto dto);
        Task SetGlobalCommissionAsync(GlobalCommissionDto dto);
        Task SuspendUserAsync(Guid userId, SuspendUserDto dto);
    }
}
