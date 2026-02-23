using ServiceCenterManagement.DTOs.ServiceRequests;
using System;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public interface IServiceRequestService
    {
        Task<ServiceRequestResponseDto> CreateRequestAsync(Guid requestingUserId, CreateServiceRequestDto dto);
        Task<ServiceRequestResponseDto> GetRequestByIdAsync(Guid id, Guid requestingUserId, bool isAdmin);
        Task UpdateStatusAsync(Guid id, Guid requestingUserId, bool isAdmin, UpdateServiceRequestStatusDto dto);
        Task ProcessAssignmentAsync(Guid id, Guid requestingUserId, AssignmentDecisionDto dto);
        Task<DisputeResponseDto> RaiseDisputeAsync(Guid id, Guid requestingUserId, RaiseDisputeDto dto);
    }
}
