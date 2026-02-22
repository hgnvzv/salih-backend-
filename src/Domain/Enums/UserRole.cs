namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// User roles defining access levels and permissions in the marketplace.
    /// Business Rule: Role determines API access, dashboard visibility, and monetization features.
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Unauthenticated visitor - can browse limited listings only
        /// </summary>
        Guest = 0,

        /// <summary>
        /// Buyer - can purchase items, leave reviews, manage orders
        /// </summary>
        Buyer = 1,

        /// <summary>
        /// Restaurant/Seller - can list items, manage inventory, view sales analytics
        /// </summary>
        Restaurant = 2,

        /// <summary>
        /// Auditor - can moderate listings, verify restaurants, handle reports
        /// </summary>
        Auditor = 3,

        /// <summary>
        /// Admin - full system access, user management, financial controls
        /// </summary>
        Admin = 4
    }
}
