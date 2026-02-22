namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Account lifecycle states for users and restaurants.
    /// Business Rule: Status affects login ability and platform access.
    /// </summary>
    public enum AccountStatus
    {
        /// <summary>
        /// New account, pending email/phone verification
        /// </summary>
        PendingVerification = 0,

        /// <summary>
        /// Active account with full access
        /// </summary>
        Active = 1,

        /// <summary>
        /// Temporarily suspended due to violations or non-payment
        /// </summary>
        Suspended = 2,

        /// <summary>
        /// Permanently banned from platform
        /// </summary>
        Banned = 3,

        /// <summary>
        /// Account deactivated by user
        /// </summary>
        Deactivated = 4
    }
}
