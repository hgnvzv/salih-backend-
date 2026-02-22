namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Restaurant verification states for trust and safety.
    /// Business Rule: Only verified restaurants can list items. Verification increases buyer confidence.
    /// </summary>
    public enum VerificationStatus
    {
        /// <summary>
        /// New restaurant registration, documents pending
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Documents submitted, under auditor review
        /// </summary>
        UnderReview = 1,

        /// <summary>
        /// Additional information requested by auditor
        /// </summary>
        AdditionalInfoRequired = 2,

        /// <summary>
        /// Fully verified restaurant - can list and sell
        /// </summary>
        Verified = 3,

        /// <summary>
        /// Verification rejected - cannot list items
        /// </summary>
        Rejected = 4,

        /// <summary>
        /// Previously verified but verification revoked
        /// </summary>
        Revoked = 5
    }
}
