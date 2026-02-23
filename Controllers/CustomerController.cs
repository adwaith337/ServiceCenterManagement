using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceCenterManagement.DTOs.Customer;
using ServiceCenterManagement.Services;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/customers")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        /// <summary>PUT /api/customers/{id}/location — Update the customer's current service location.</summary>
        [HttpPut("{id:guid}/location")]
        public async Task<IActionResult> UpdateLocation(Guid id, [FromBody] UpdateLocationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                await _customerService.UpdateLocationAsync(id, userId, dto);
                return Ok(new { Message = "Location updated successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        /// <summary>
        /// GET /api/customers/nearby-centres — Return active service centres sorted by distance.
        /// Supports filters: specialization, minRating, radiusKm.
        /// </summary>
        [HttpGet("nearby-centres")]
        public async Task<IActionResult> GetNearbyCentres(
            [FromQuery] double latitude,
            [FromQuery] double longitude,
            [FromQuery] double radiusKm = 10,
            [FromQuery] string? specialization = null,
            [FromQuery] decimal? minRating = null)
        {
            var centres = await _customerService.GetNearbyCentresAsync(
                latitude, longitude, radiusKm, specialization, minRating);

            return Ok(centres);
        }

        /// <summary>GET /api/customers/{id}/history — Retrieve complete service history with bills.</summary>
        [HttpGet("{id:guid}/history")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> GetServiceHistory(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                var history = await _customerService.GetServiceHistoryAsync(id, userId, isAdmin);
                return Ok(history);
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

        /// <summary>POST /api/customers/{id}/reviews — Post a post-service star rating and text review.</summary>
        [HttpPost("{id:guid}/reviews")]
        public async Task<IActionResult> PostReview(Guid id, [FromBody] CreateReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var review = await _customerService.PostReviewAsync(id, userId, dto);
                return CreatedAtAction(nameof(PostReview), new { id }, review);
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
