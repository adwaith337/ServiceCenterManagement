using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Admin;
using ServiceCenterManagement.Entities;
using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Services
{
    public class AdminService : IAdminService
    {
        private readonly ServiceHubDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminService(ServiceHubDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IEnumerable<PendingCentreDto>> GetPendingCentresAsync()
        {
            var centres = await _context.ServiceCentreProfiles
                .AsNoTracking()
                .Include(sc => sc.ApplicationUser)
                .Where(sc => sc.ApprovalStatus == ApprovalStatus.Pending)
                .OrderBy(sc => sc.BusinessName)
                .ToListAsync();

            return centres.Select(sc => new PendingCentreDto
            {
                ProfileId = sc.Id,
                BusinessName = sc.BusinessName,
                OwnerName = sc.OwnerName,
                Email = sc.ApplicationUser.Email ?? string.Empty,
                Specializations = sc.Specializations,
                ApprovalStatus = sc.ApprovalStatus
            });
        }

        public async Task ApproveCentreAsync(Guid centreId, ApproveCentreDto dto)
        {
            if (dto.Status == ApprovalStatus.Pending)
                throw new InvalidOperationException("Cannot set approval status back to Pending.");

            var centre = await _context.ServiceCentreProfiles.FindAsync(centreId)
                ?? throw new KeyNotFoundException("Service centre not found.");

            centre.ApprovalStatus = dto.Status;
            await _context.SaveChangesAsync();
        }

        public async Task SetGlobalCommissionAsync(GlobalCommissionDto dto)
        {
            const string key = "DefaultCommissionRate";

            var setting = await _context.GlobalSettings.FirstOrDefaultAsync(gs => gs.Key == key);
            if (setting == null)
            {
                _context.GlobalSettings.Add(new GlobalSettings
                {
                    Key = key,
                    Value = dto.DefaultCommissionRate.ToString("F2"),
                    UpdatedAt = DateTime.UtcNow
                });
            }
            else
            {
                setting.Value = dto.DefaultCommissionRate.ToString("F2");
                setting.UpdatedAt = DateTime.UtcNow;
            }

            // Apply the new global rate to all centres that have not been individually configured
            // (those still at default 0 commission rate)
            var centres = await _context.ServiceCentreProfiles
                .Where(sc => sc.CommissionRate == 0)
                .ToListAsync();

            foreach (var centre in centres)
                centre.CommissionRate = dto.DefaultCommissionRate;

            await _context.SaveChangesAsync();
        }

        public async Task SuspendUserAsync(Guid userId, SuspendUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new KeyNotFoundException("User not found.");

            if (dto.Suspend)
            {
                // Lock out indefinitely
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            }
            else
            {
                // Lift suspension
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
            }

            // Mirror status on profile records for API visibility
            var customerProfile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(c => c.ApplicationUserId == userId);

            var centreProfile = await _context.ServiceCentreProfiles
                .FirstOrDefaultAsync(sc => sc.ApplicationUserId == userId);

            if (centreProfile != null)
                centreProfile.ApprovalStatus = dto.Suspend ? ApprovalStatus.Suspended : ApprovalStatus.Approved;

            await _context.SaveChangesAsync();
        }
    }
}
