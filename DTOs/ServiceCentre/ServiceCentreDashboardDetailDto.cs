using ServiceCenterManagement.Enums;
using System;
using System.Collections.Generic;

namespace ServiceCenterManagement.DTOs.ServiceCentre
{
    public class ServiceCentreDashboardDetailDto
    {
        public Guid ProfileId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
        public decimal Rating { get; set; }
        public int ActiveJobsCount { get; set; }
        public int CompletedJobsCount { get; set; }
        public decimal TotalEarnings { get; set; }
        public IList<ServiceCentreRequestItemDto> RecentRequests { get; set; } = new List<ServiceCentreRequestItemDto>();
    }
}
