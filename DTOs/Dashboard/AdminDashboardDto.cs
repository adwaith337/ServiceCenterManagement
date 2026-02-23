namespace ServiceCenterManagement.DTOs.Dashboard
{
    public class AdminDashboardDto
    {
        public int TotalCustomers { get; set; }
        public int TotalServiceCentres { get; set; }
        public int PendingApprovals { get; set; }
        
        public int TotalServiceRequests { get; set; }
        public decimal TotalPlatformRevenue { get; set; }
    }
}
