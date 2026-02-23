using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Billing;
using ServiceCenterManagement.Entities;
using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public class BillingService : IBillingService
    {
        private readonly ServiceHubDbContext _context;

        public BillingService(ServiceHubDbContext context)
        {
            _context = context;
        }

        public async Task<BillResponseDto> GenerateBillAsync(Guid requestingUserId, GenerateBillDto dto)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.ServiceCentre)
                .Include(sr => sr.Bill)
                .FirstOrDefaultAsync(sr => sr.Id == dto.ServiceRequestId)
                ?? throw new KeyNotFoundException("Service request not found.");

            if (request.ServiceCentre.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You can only generate bills for your own service requests.");

            if (request.Bill != null)
                throw new InvalidOperationException("A bill already exists for this service request.");

            var accessoriesTotal = dto.Accessories.Sum(a => a.UnitPrice * a.Quantity);
            var grandTotal = dto.ServiceCharges + accessoriesTotal;
            var accessoriesJson = JsonSerializer.Serialize(dto.Accessories);

            var bill = new Bill
            {
                ServiceRequestId = request.Id,
                ServiceCharges = dto.ServiceCharges,
                Accessories = accessoriesJson,
                AccessoriesTotal = accessoriesTotal,
                GrandTotal = grandTotal,
                CustomerStatus = BillCustomerStatus.Pending,
                PaymentStatus = PaymentStatus.Unpaid
            };

            _context.Bills.Add(bill);
            await _context.SaveChangesAsync();

            return MapToResponse(bill, dto.Accessories);
        }

        public async Task<BillResponseDto> ProcessCustomerDecisionAsync(
            Guid billId, Guid requestingUserId, CustomerBillDecisionDto dto)
        {
            if (dto.Decision == BillCustomerStatus.Pending)
                throw new InvalidOperationException("Cannot set bill status back to Pending.");

            var bill = await _context.Bills
                .Include(b => b.ServiceRequest)
                    .ThenInclude(sr => sr.Customer)
                .FirstOrDefaultAsync(b => b.Id == billId)
                ?? throw new KeyNotFoundException("Bill not found.");

            if (bill.ServiceRequest.Customer.ApplicationUserId != requestingUserId)
                throw new UnauthorizedAccessException("You can only approve or reject your own bills.");

            if (bill.CustomerStatus != BillCustomerStatus.Pending)
                throw new InvalidOperationException("This bill has already been reviewed.");

            bill.CustomerStatus = dto.Decision;
            await _context.SaveChangesAsync();

            var accessories = DeserializeAccessories(bill.Accessories);
            return MapToResponse(bill, accessories);
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(Guid billId, Guid requestingUserId, bool isAdmin)
        {
            var bill = await _context.Bills
                .AsNoTracking()
                .Include(b => b.ServiceRequest)
                    .ThenInclude(sr => sr.Customer)
                        .ThenInclude(c => c.ApplicationUser)
                .Include(b => b.ServiceRequest)
                    .ThenInclude(sr => sr.ServiceCentre)
                .FirstOrDefaultAsync(b => b.Id == billId)
                ?? throw new KeyNotFoundException("Bill not found.");

            if (!isAdmin &&
                bill.ServiceRequest.Customer.ApplicationUserId != requestingUserId &&
                bill.ServiceRequest.ServiceCentre.ApplicationUserId != requestingUserId)
            {
                throw new UnauthorizedAccessException("You are not authorised to download this invoice.");
            }

            var accessories = DeserializeAccessories(bill.Accessories);
            return BuildTextInvoice(bill, accessories);
        }

        // ?? Helpers ????????????????????????????????????????????????????????????????

        private static BillResponseDto MapToResponse(Bill bill, IList<AccessoryLineItemDto> accessories) =>
            new()
            {
                BillId = bill.Id,
                ServiceRequestId = bill.ServiceRequestId,
                ServiceCharges = bill.ServiceCharges,
                Accessories = accessories,
                AccessoriesTotal = bill.AccessoriesTotal,
                GrandTotal = bill.GrandTotal,
                CustomerStatus = bill.CustomerStatus,
                PaymentStatus = bill.PaymentStatus
            };

        private static IList<AccessoryLineItemDto> DeserializeAccessories(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<AccessoryLineItemDto>();

            return JsonSerializer.Deserialize<List<AccessoryLineItemDto>>(json)
                   ?? new List<AccessoryLineItemDto>();
        }

        /// <summary>
        /// Generates a plain-text invoice encoded as UTF-8 bytes.
        /// Replace with a PDF library (e.g., QuestPDF) when available.
        /// </summary>
        private static byte[] BuildTextInvoice(Bill bill, IList<AccessoryLineItemDto> accessories)
        {
            var sb = new StringBuilder();
            var sr = bill.ServiceRequest;

            sb.AppendLine("==================================================");
            sb.AppendLine("                  SERVICEHUB INVOICE               ");
            sb.AppendLine("==================================================");
            sb.AppendLine($"Invoice #   : {bill.Id}");
            sb.AppendLine($"Date        : {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Customer    : {sr.Customer.Name}");
            sb.AppendLine($"Email       : {sr.Customer.ApplicationUser?.Email}");
            sb.AppendLine($"Centre      : {sr.ServiceCentre.BusinessName}");
            sb.AppendLine($"Request ID  : {sr.Id}");
            sb.AppendLine($"Issue       : {sr.IssueDescription}");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine("CHARGES:");
            sb.AppendLine($"  Service Charges        : {bill.ServiceCharges,10:F2}");

            if (accessories.Any())
            {
                sb.AppendLine("  Accessories:");
                foreach (var item in accessories)
                    sb.AppendLine($"    {item.Name,-30} x{item.Quantity}  @ {item.UnitPrice:F2}  = {item.UnitPrice * item.Quantity:F2}");
            }

            sb.AppendLine($"  Accessories Total      : {bill.AccessoriesTotal,10:F2}");
            sb.AppendLine("  ................................................");
            sb.AppendLine($"  GRAND TOTAL            : {bill.GrandTotal,10:F2}");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Payment Status : {bill.PaymentStatus}");
            sb.AppendLine($"Customer Decision : {bill.CustomerStatus}");
            sb.AppendLine("==================================================");

            return Encoding.UTF8.GetBytes(sb.ToString());
        }
    }
}
