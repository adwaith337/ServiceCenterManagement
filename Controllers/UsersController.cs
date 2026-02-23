using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Data;
using ServiceCenterManagement.DTOs.Users;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenterManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly ServiceHubDbContext _context;

        public UsersController(ServiceHubDbContext context)
        {
            _context = context;
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.CustomerProfiles
                .Include(c => c.ApplicationUser)
                .Select(c => new
                {
                    ProfileId = c.Id,
                    UserId = c.ApplicationUserId,
                    Name = c.Name,
                    Email = c.ApplicationUser.Email,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("centres")]
        public async Task<IActionResult> GetServiceCentres()
        {
            var centres = await _context.ServiceCentreProfiles
                .Include(sc => sc.ApplicationUser)
                .Select(sc => new
                {
                    ProfileId = sc.Id,
                    UserId = sc.ApplicationUserId,
                    BusinessName = sc.BusinessName,
                    OwnerName = sc.OwnerName,
                    Email = sc.ApplicationUser.Email,
                    Status = sc.ApprovalStatus,
                    Rating = sc.Rating
                })
                .ToListAsync();

            return Ok(centres);
        }
    }
}
