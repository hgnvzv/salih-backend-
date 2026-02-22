namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Actions that are audited for compliance and security.
    /// Business Rule: All sensitive operations must create an audit log entry.
    /// </summary>
    public enum AuditAction
    {
        UserRegistered = 1,
        UserLogin = 2,
        UserLogout = 3,
        UserUpdated = 4,
        UserSuspended = 5,
        
        RestaurantCreated = 10,
        RestaurantVerified = 11,
        RestaurantRejected = 12,
        RestaurantUpdated = 13,
        
        ListingCreated = 20,
        ListingApproved = 21,
        ListingRejected = 22,
        ListingUpdated = 23,
        ListingDeleted = 24,
        
        OrderCreated = 30,
        OrderPaid = 31,
        OrderConfirmed = 32,
        OrderCancelled = 33,
        OrderCompleted = 34,
        OrderDisputed = 35,
        
        PaymentCaptured = 40,
        PaymentReleased = 41,
        PaymentRefunded = 42,
        
        ReviewSubmitted = 50,
        ReportSubmitted = 51,
        ReportResolved = 52
    }
}
