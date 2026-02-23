using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.ServiceRequests;
using ServiceCenterManagement.Entities;
using ServiceCenterManagement.Enums;
using System;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly ServiceHubDbContext _context;

        public ServiceRequestService(ServiceHubDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceRequestResponseDto> CreateRequestAsync(Guid requestingUserId, CreateServiceRequestDto dto)
        {
            var customer = await _context.CustomerProfiles
                .FirstOrDefaultAsync(c => c.ApplicationUserId == requestingUserId)
                ?? throw new KeyNotFoundException("Customer profile not found.");

            var centre = await _context.ServiceCentreProfiles.FindAsync(dto.ServiceCentreId);
            if (centre == null || centre.ApprovalStatus != ApprovalStatus.Approved)
                throw new InvalidOperationException("Invalid or unapproved service centre.");

            var request = new ServiceRequest
            {
                CustomerId = customer.Id,
                ServiceCentreId = centre.Id,
                IssueDescription = dto.IssueDescription,
                IssueImages = dto.IssueImagesUrls,
                PickupRequired = dto.PickupRequired,
                DeliveryRequired = dto.DeliveryRequired,
                PreferredSlot = dto.PreferredSlot,
                Status = ServiceRequestStatus.Requested
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return MapToResponse(request, customer.Name, centre.BusinessName);
        }

        public async Task<ServiceRequestResponseDto> GetRequestByIdAsync(Guid id, Guid requestingUserId, bool isAdmin)
        {
            var request = await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Customer)
                .Include(sr => sr.ServiceCentre)
                .FirstOrDefaultAsync(sr => sr.Id == id)
                ?? throw new KeyNotFoundException("Service request not found.");

            if (!isAdmin &&
                request.Customer.ApplicationUserId != requestingUserId &&
                request.ServiceCentre.ApplicationUserId != requestingUserId)
            {
                throw new UnauthorizedAccessException("You are not authorised to view this request.");
            }

            return MapToResponse(request, request.Customer.Name, request.ServiceCentre.BusinessName);
        }

        public async Task UpdateStatusAsync(Guid id, Guid requestingUserId, bool isAdmin, UpdateServiceRequestStatusDto dto)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.ServiceCentre)
                .FirstOrDefaultAsync(sr => sr.Id == id)
                ?? throw new KeyNotFoundException("Service request not found.");

            if (!isAdmin && request.ServiceCentre.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to update this request.");

            request.Status = dto.Status;
            await _context.SaveChangesAsync();
        }

        public async Task ProcessAssignmentAsync(Guid id, Guid requestingUserId, AssignmentDecisionDto dto)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.ServiceCentre)
                .FirstOrDefaultAsync(sr => sr.Id == id)
                ?? throw new KeyNotFoundException("Service request not found.");

            if (request.ServiceCentre.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to act on this request.");

            if (request.Status != ServiceRequestStatus.Requested)
                throw new InvalidOperationException("Only requests in 'Requested' state can be accepted or rejected.");

            request.Status = dto.Accept ? ServiceRequestStatus.Accepted : ServiceRequestStatus.Rejected;
            await _context.SaveChangesAsync();
        }

        public async Task<DisputeResponseDto> RaiseDisputeAsync(Guid id, Guid requestingUserId, RaiseDisputeDto dto)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Dispute)
                .FirstOrDefaultAsync(sr => sr.Id == id)
                ?? throw new KeyNotFoundException("Service request not found.");

            if (request.Customer.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You are not authorised to raise a dispute for this request.");

            if (request.Dispute != null)
                throw new InvalidOperationException("A dispute has already been raised for this service request.");

            var dispute = new Dispute
            {
                ServiceRequestId = request.Id,
                RaisedByCustomerId = request.CustomerId,
                Reason = dto.Reason,
                Description = dto.Description
            };

            _context.Disputes.Add(dispute);
            await _context.SaveChangesAsync();

            return new DisputeResponseDto
            {
                DisputeId = dispute.Id,
                ServiceRequestId = dispute.ServiceRequestId,
                Reason = dispute.Reason,
                Description = dispute.Description,
                Status = dispute.Status,
                CreatedAt = dispute.CreatedAt
            };
        }

        // ?? Helpers ????????????????????????????????????????????????????????????????

        private static ServiceRequestResponseDto MapToResponse(
            ServiceRequest sr, string customerName, string centreName) =>
            new()
            {
                Id = sr.Id,
                CustomerId = sr.CustomerId,
                CustomerName = customerName,
                ServiceCentreId = sr.ServiceCentreId,
                ServiceCentreName = centreName,
                IssueDescription = sr.IssueDescription,
                IssueImages = sr.IssueImages,
                Status = sr.Status,
                PickupRequired = sr.PickupRequired,
                DeliveryRequired = sr.DeliveryRequired,
                PreferredSlot = sr.PreferredSlot,
                CreatedAt = sr.CreatedAt
            };
    }
}
