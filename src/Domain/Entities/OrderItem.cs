using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Individual line item within an order.
    /// Business Rule: Captures snapshot of listing details at time of purchase for audit purposes.
    /// </summary>
    public class OrderItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to order
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Navigation property to order
        /// </summary>
        public Order Order { get; set; } = null!;

        /// <summary>
        /// Foreign key to listing (at time of order)
        /// </summary>
        public Guid ListingId { get; set; }

        /// <summary>
        /// Navigation property to listing
        /// </summary>
        public Listing Listing { get; set; } = null!;

        /// <summary>
        /// Snapshot: Listing title at time of order
        /// </summary>
        [Required, MaxLength(200)]
        public string ListingTitle { get; set; } = string.Empty;

        /// <summary>
        /// Snapshot: Listing type at time of order
        /// </summary>
        public int ListingType { get; set; }

        /// <summary>
        /// Quantity ordered
        /// </summary>
        [Range(0.01, 100000)]
        public decimal Quantity { get; set; }

        /// <summary>
        /// Unit of measurement
        /// </summary>
        [MaxLength(50)]
        public string Unit { get; set; } = "pcs";

        /// <summary>
        /// Price per unit at time of order
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Total price for this line item (Quantity * UnitPrice)
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Commission amount for this item
        /// </summary>
        public decimal CommissionAmount { get; set; }

        /// <summary>
        /// Seller payout for this item
        /// </summary>
        public decimal SellerPayout { get; set; }

        /// <summary>
        /// When item was added to order
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
