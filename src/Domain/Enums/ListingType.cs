namespace RestaurantWasteSolution.Domain.Enums
{
    /// <summary>
    /// Types of items that can be listed on the marketplace.
    /// Business Rule: Different types may have different commission rates and listing fees.
    /// </summary>
    public enum ListingType
    {
        /// <summary>
        /// Surplus prepared food - time-sensitive, highest discount
        /// </summary>
        SurplusFood = 1,

        /// <summary>
        /// Raw ingredients and materials
        /// </summary>
        RawMaterials = 2,

        /// <summary>
        /// Kitchen equipment and tools
        /// </summary>
        KitchenTools = 3
    }
}
