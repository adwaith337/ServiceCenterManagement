using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Dashboard;
using ServiceCenterManagement.Enums;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ServiceHubDbContext _context;

        public DashboardController(ServiceHubDbContext context)
        {
            _context = context;
        }

        [HttpGet("customer")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCustomerDashboard()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized();

            var customer = await _context.CustomerProfiles
                .Include(c => c.ApplicationUser)
                .Include(c => c.ServiceRequests)
                    .ThenInclude(sr => sr.ServiceCentre)
                .Include(c => c.ServiceRequests)
                    .ThenInclude(sr => sr.Bill)
                .FirstOrDefaultAsync(c => c.ApplicationUserId == userId);

            if (customer == null)
                return NotFound("Customer profile not found.");

            var dto = new CustomerDashboardDto
            {
                ProfileId = customer.Id,
                Name = customer.Name,
                Email = customer.ApplicationUser.Email ?? string.Empty,
                RecentRequests = customer.ServiceRequests.OrderByDescending(sr => sr.CreatedAt).Select(sr => new CustomerServiceRequestSummaryDto
                {
                    RequestId = sr.Id,
                    ServiceCentreName = sr.ServiceCentre.BusinessName,
                    IssueDescription = sr.IssueDescription,
                    Status = sr.Status,
                    CreatedAt = sr.CreatedAt,
                    GrandTotal = sr.Bill?.GrandTotal
                }).ToList()
            };

            return Ok(dto);
        }

        [HttpGet("servicecentre")]
        [Authorize(Roles = "ServiceCentre")]
        public async Task<IActionResult> GetServiceCentreDashboard()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized();

            var centre = await _context.ServiceCentreProfiles
                .Include(sc => sc.ApplicationUser)
                .Include(sc => sc.ServiceRequests)
                    .ThenInclude(sr => sr.Customer)
                .Include(sc => sc.ServiceRequests)
                    .ThenInclude(sr => sr.Bill)
                .FirstOrDefaultAsync(sc => sc.ApplicationUserId == userId);

            if (centre == null)
                return NotFound("Service Centre profile not found.");

            var requests = centre.ServiceRequests.ToList();

            var dto = new ServiceCentreDashboardDto
            {
                ProfileId = centre.Id,
                BusinessName = centre.BusinessName,
                Email = centre.ApplicationUser.Email ?? string.Empty,
                ApprovalStatus = centre.ApprovalStatus,
                Rating = centre.Rating,
                CommissionRate = centre.CommissionRate,

                NewRequestsCount = requests.Count(sr => sr.Status == ServiceRequestStatus.Requested),
                ActiveRequestsCount = requests.Count(sr => sr.Status == ServiceRequestStatus.Accepted || sr.Status == ServiceRequestStatus.InProgress),
                CompletedRequestsCount = requests.Count(sr => sr.Status == ServiceRequestStatus.Completed),

                TotalRevenue = requests.Where(sr => sr.Bill != null && sr.Bill.PaymentStatus == PaymentStatus.Paid)
                                       .Sum(sr => sr.Bill!.GrandTotal),

                RecentJobs = requests.OrderByDescending(sr => sr.CreatedAt).Take(10).Select(sr => new CentreServiceRequestSummaryDto
                {
                    RequestId = sr.Id,
                    CustomerName = sr.Customer.Name,
                    Status = sr.Status,
                    CreatedAt = sr.CreatedAt
                }).ToList()
            };

            return Ok(dto);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var totalCustomers = await _context.CustomerProfiles.CountAsync();
            var totalCentres = await _context.ServiceCentreProfiles.CountAsync();
            var pendingApprovals = await _context.ServiceCentreProfiles.CountAsync(sc => sc.ApprovalStatus == ApprovalStatus.Pending);
            
            var totalRequests = await _context.ServiceRequests.CountAsync();

            // Total platform revenue = sum of (commission rate * grand total) for paid bills
            // For simplicity in memory calculation (or could use complex SQL):
            var paidBills = await _context.Bills
                .Include(b => b.ServiceRequest)
                    .ThenInclude(sr => sr.ServiceCentre)
                .Where(b => b.PaymentStatus == PaymentStatus.Paid)
                .ToListAsync();

            var totalPlatformRevenue = paidBills.Sum(b => b.GrandTotal * (b.ServiceRequest.ServiceCentre.CommissionRate / 100));

            var dto = new AdminDashboardDto
            {
                TotalCustomers = totalCustomers,
                TotalServiceCentres = totalCentres,
                PendingApprovals = pendingApprovals,
                TotalServiceRequests = totalRequests,
                TotalPlatformRevenue = totalPlatformRevenue
            };

            return Ok(dto);
        }
    }
}
