using System;
using System.Collections.Generic;
using ServiceCenterManagement.Enums;

namespace ServiceCenterManagement.DTOs.Dashboard
{
    public class CustomerDashboardDto
    {
        public Guid ProfileId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        public List<CustomerServiceRequestSummaryDto> RecentRequests { get; set; } = new();
    }

    public class CustomerServiceRequestSummaryDto
    {
        public Guid RequestId { get; set; }
        public string ServiceCentreName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public ServiceRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal? GrandTotal { get; set; }
    }
}
