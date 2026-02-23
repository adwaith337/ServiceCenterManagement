using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceCenterManagement.DTOs.Admin;
using ServiceCenterManagement.Services;
using System;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>GET /api/admin/centres/pending — List service centres awaiting verification.</summary>
        [HttpGet("centres/pending")]
        public async Task<IActionResult> GetPendingCentres()
        {
            var centres = await _adminService.GetPendingCentresAsync();
            return Ok(centres);
        }

        /// <summary>PATCH /api/admin/centres/{id}/approve — Approve or reject a service centre registration.</summary>
        [HttpPatch("centres/{id:guid}/approve")]
        public async Task<IActionResult> ApproveCentre(Guid id, [FromBody] ApproveCentreDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _adminService.ApproveCentreAsync(id, dto);
                return Ok(new { Message = $"Service centre status updated to {dto.Status}." });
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

        /// <summary>PUT /api/admin/commissions — Set the global default commission rate for the platform.</summary>
        [HttpPut("commissions")]
        public async Task<IActionResult> SetGlobalCommission([FromBody] GlobalCommissionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _adminService.SetGlobalCommissionAsync(dto);
            return Ok(new { Message = $"Global default commission rate set to {dto.DefaultCommissionRate}%." });
        }

        /// <summary>PATCH /api/admin/users/{id}/suspend — Suspend or lift a suspension on a customer or service centre account.</summary>
        [HttpPatch("users/{id:guid}/suspend")]
        public async Task<IActionResult> SuspendUser(Guid id, [FromBody] SuspendUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _adminService.SuspendUserAsync(id, dto);
                var action = dto.Suspend ? "suspended" : "reinstated";
                return Ok(new { Message = $"User account has been {action} successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
