using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceCenterManagement.DTOs.ServiceRequests;
using ServiceCenterManagement.Services;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/requests")]
    [ApiController]
    [Authorize]
    public class ServiceRequestController : ControllerBase
    {
        private readonly IServiceRequestService _requestService;

        public ServiceRequestController(IServiceRequestService requestService)
        {
            _requestService = requestService;
        }

        /// <summary>POST /api/requests — Book a new service appointment.</summary>
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateServiceRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var result = await _requestService.CreateRequestAsync(userId, dto);
                return CreatedAtAction(nameof(GetRequestById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        /// <summary>GET /api/requests/{id} — Get a service request by ID.</summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetRequestById(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                var result = await _requestService.GetRequestByIdAsync(id, userId, isAdmin);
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

        /// <summary>PATCH /api/requests/{id}/status — Update repair status (ServiceCentre or Admin).</summary>
        [HttpPatch("{id:guid}/status")]
        [Authorize(Roles = "ServiceCentre,Admin")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateServiceRequestStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                await _requestService.UpdateStatusAsync(id, userId, isAdmin, dto);
                return Ok(new { Message = "Status updated successfully.", NewStatus = dto.Status.ToString() });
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

        /// <summary>PATCH /api/requests/{id}/assignment — Service centre accepts or rejects an incoming request.</summary>
        [HttpPatch("{id:guid}/assignment")]
        [Authorize(Roles = "ServiceCentre")]
        public async Task<IActionResult> ProcessAssignment(Guid id, [FromBody] AssignmentDecisionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                await _requestService.ProcessAssignmentAsync(id, userId, dto);
                var decision = dto.Accept ? "Accepted" : "Rejected";
                return Ok(new { Message = $"Service request {decision} successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        /// <summary>POST /api/requests/{id}/dispute — Customer raises a dispute regarding service or billing.</summary>
        [HttpPost("{id:guid}/dispute")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RaiseDispute(Guid id, [FromBody] RaiseDisputeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var result = await _requestService.RaiseDisputeAsync(id, userId, dto);
                return CreatedAtAction(nameof(GetRequestById), new { id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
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
