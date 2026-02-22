namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Premium subscription tiers for restaurant monetization.
    /// Business Rule: Higher tiers unlock reduced commission rates and premium features.
    /// </summary>
    public enum PremiumTier
    {
        /// <summary>
        /// Free tier - standard commission rates
        /// </summary>
        Free = 0,

        /// <summary>
        /// Basic premium - reduced commission, priority support
        /// </summary>
        Silver = 1,

        /// <summary>
        /// Mid-tier - lower commission, analytics dashboard, featured placement
        /// </summary>
        Gold = 2,

        /// <summary>
        /// Top tier - lowest commission, dedicated account manager, API access
        /// </summary>
        Platinum = 3
    }
}
