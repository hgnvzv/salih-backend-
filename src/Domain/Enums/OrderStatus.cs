namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Order lifecycle states for transaction management.
    /// Business Rule: Status transitions are controlled and logged for audit trail.
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// Order created, awaiting payment
        /// </summary>
        PendingPayment = 0,

        /// <summary>
        /// Payment received, held in escrow
        /// </summary>
        Paid = 1,

        /// <summary>
        /// Seller confirmed order, preparing for pickup/delivery
        /// </summary>
        Confirmed = 2,

        /// <summary>
        /// Order ready for buyer pickup
        /// </summary>
        ReadyForPickup = 3,

        /// <summary>
        /// Order handed to delivery service
        /// </summary>
        InTransit = 4,

        /// <summary>
        /// Order delivered/collected by buyer
        /// </summary>
        Delivered = 5,

        /// <summary>
        /// Buyer confirmed receipt, payment released to seller
        /// </summary>
        Completed = 6,

        /// <summary>
        /// Cancellation requested
        /// </summary>
        CancellationRequested = 7,

        /// <summary>
        /// Order cancelled, refund processed
        /// </summary>
        Cancelled = 8,

        /// <summary>
        /// Dispute raised, under investigation
        /// </summary>
        Disputed = 9,

        /// <summary>
        /// Dispute resolved
        /// </summary>
        Resolved = 10
    }
}
