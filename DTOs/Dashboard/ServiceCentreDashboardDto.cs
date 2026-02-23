using System;
using System.Collections.Generic;
using ServiceCenterManagement.Enums;

namespace ServiceCenterManagement.DTOs.Dashboard
{
    public class ServiceCentreDashboardDto
    {
        public Guid ProfileId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
        public decimal Rating { get; set; }
        public decimal CommissionRate { get; set; }
        
        public int NewRequestsCount { get; set; }
        public int ActiveRequestsCount { get; set; }
        public int CompletedRequestsCount { get; set; }
        
        public decimal TotalRevenue { get; set; }
        
        public List<CentreServiceRequestSummaryDto> RecentJobs { get; set; } = new();
    }

    public class CentreServiceRequestSummaryDto
    {
        public Guid RequestId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public ServiceRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
