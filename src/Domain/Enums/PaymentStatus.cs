namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Payment transaction states for financial tracking.
    /// Business Rule: All financial state changes are immutable and auditable.
    /// </summary>
    public enum PaymentStatus
    {
        /// <summary>
        /// Payment initiated, awaiting processor response
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Payment successfully captured
        /// </summary>
        Captured = 1,

        /// <summary>
        /// Funds held in platform escrow
        /// </summary>
        InEscrow = 2,

        /// <summary>
        /// Funds released to seller
        /// </summary>
        Released = 3,

        /// <summary>
        /// Refund initiated
        /// </summary>
        Refunding = 4,

        /// <summary>
        /// Refund completed
        /// </summary>
        Refunded = 5,

        /// <summary>
        /// Payment failed or declined
        /// </summary>
        Failed = 6,

        /// <summary>
        /// Payment disputed by buyer
        /// </summary>
        Disputed = 7
    }
}
