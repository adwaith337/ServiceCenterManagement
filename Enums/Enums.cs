namespace ServiceCenterManagement.Enums
{
    public enum ApprovalStatus
    {
        Pending,
        Approved,
        Rejected,
        Suspended
    }

    public enum ServiceRequestStatus
    {
        Requested,
        Accepted,
        InProgress,
        Completed,
        Rejected
    }

    public enum BillCustomerStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public enum PaymentStatus
    {
        Unpaid,
        Paid,
        Refunded
    }

    public enum DisputeStatus
    {
        Open,
        UnderReview,
        Resolved,
        Closed
    }
}
