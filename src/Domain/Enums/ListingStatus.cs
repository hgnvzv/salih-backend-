namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Listing lifecycle states for surplus food, raw materials, and tools.
    /// Business Rule: Status controls visibility, purchaseability, and search indexing.
    /// </summary>
    public enum ListingStatus
    {
        /// <summary>
        /// New listing, pending moderator approval
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Approved and visible to buyers
        /// </summary>
        Active = 1,

        /// <summary>
        /// Rejected by moderator with reason
        /// </summary>
        Rejected = 2,

        /// <summary>
        /// Temporarily hidden by seller
        /// </summary>
        Paused = 3,

        /// <summary>
        /// Sold out or expired
        /// </summary>
        Completed = 4,

        /// <summary>
        /// Removed by moderator for violation
        /// </summary>
        Removed = 5,

        /// <summary>
        /// Deleted by seller (soft delete)
        /// </summary>
        Deleted = 6
    }
}
