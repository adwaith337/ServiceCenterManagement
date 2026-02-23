using ServiceCenterManagement.DTOs.Billing;
using System;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public interface IBillingService
    {
        Task<BillResponseDto> GenerateBillAsync(Guid requestingUserId, GenerateBillDto dto);
        Task<BillResponseDto> ProcessCustomerDecisionAsync(Guid billId, Guid requestingUserId, CustomerBillDecisionDto dto);
        Task<byte[]> GenerateInvoicePdfAsync(Guid billId, Guid requestingUserId, bool isAdmin);
    }
}
