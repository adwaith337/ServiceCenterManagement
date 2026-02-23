using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceCenterManagement.DTOs.Billing;
using ServiceCenterManagement.Services;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/bills")]
    [ApiController]
    [Authorize]
    public class BillingController : ControllerBase
    {
        private readonly IBillingService _billingService;

        public BillingController(IBillingService billingService)
        {
            _billingService = billingService;
        }

        /// <summary>
        /// POST /api/bills — Generate an itemized Split Bill with typed accessory line items.
        /// Computes AccessoriesTotal and GrandTotal automatically.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "ServiceCentre")]
        public async Task<IActionResult> GenerateBill([FromBody] GenerateBillDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var result = await _billingService.GenerateBillAsync(userId, dto);
                return CreatedAtAction(nameof(GetInvoice), new { id = result.BillId }, result);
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

        /// <summary>PATCH /api/bills/{id}/customer-decision — Customer approves or rejects the estimated bill.</summary>
        [HttpPatch("{id:guid}/customer-decision")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CustomerDecision(Guid id, [FromBody] CustomerBillDecisionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = GetCurrentUserId();
                var result = await _billingService.ProcessCustomerDecisionAsync(id, userId, dto);
                return Ok(result);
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

        /// <summary>GET /api/bills/{id}/invoice — Generate and download an invoice for a completed service.</summary>
        [HttpGet("{id:guid}/invoice")]
        public async Task<IActionResult> GetInvoice(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                var pdfBytes = await _billingService.GenerateInvoicePdfAsync(id, userId, isAdmin);

                return File(pdfBytes, "text/plain", $"invoice-{id}.txt");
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
