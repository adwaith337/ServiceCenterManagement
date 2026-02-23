using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceCenterManagement.DTOs.ServiceCentre;
using ServiceCenterManagement.Services;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/centres")]
    [ApiController]
    [Authorize]
    public class ServiceCentreController : ControllerBase
    {
        private readonly IServiceCentreService _serviceCentreService;

        public ServiceCentreController(IServiceCentreService serviceCentreService)
        {
            _serviceCentreService = serviceCentreService;
        }

        /// <summary>PUT /api/centres/{id}/profile — Update business details, location, and specializations.</summary>
        [HttpPut("{id:guid}/profile")]
        [Authorize(Roles = "ServiceCentre")]
        public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateServiceCentreProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var result = await _serviceCentreService.UpdateProfileAsync(id, userId, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        /// <summary>GET /api/centres/{id}/dashboard — Summary metrics: active jobs, completed jobs, earnings.</summary>
        [HttpGet("{id:guid}/dashboard")]
        [Authorize(Roles = "ServiceCentre,Admin")]
        public async Task<IActionResult> GetDashboard(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                var dashboard = await _serviceCentreService.GetDashboardAsync(id, userId, isAdmin);
                return Ok(dashboard);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        /// <summary>GET /api/centres/{id}/requests — List all incoming, active, and completed service requests.</summary>
        [HttpGet("{id:guid}/requests")]
        [Authorize(Roles = "ServiceCentre,Admin")]
        public async Task<IActionResult> GetRequests(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                var requests = await _serviceCentreService.GetRequestsAsync(id, userId, isAdmin);
                return Ok(requests);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // ?? Helpers ????????????????????????????????????????????????????????????????

        private Guid GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : throw new UnauthorizedAccessException();
        }
    }
}
