using ServiceCenterManagement.Enums;
using System;

namespace ServiceCenterManagement.DTOs.Admin
{
    public class PendingCentreDto
    {
        public Guid ProfileId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Specializations { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
    }
}
