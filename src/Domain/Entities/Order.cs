using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Order entity representing a purchase transaction.
    /// Business Rule: Orders go through a controlled lifecycle with escrow-like payment handling.
    /// Trust & Safety: Full audit trail of all status changes.
    /// </summary>
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Human-readable order number (e.g., ORD-2026-000001)
        /// </summary>
        [Required, MaxLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// Current order status
        /// </summary>
        public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;

        /// <summary>
        /// Foreign key to buyer user
        /// </summary>
        public Guid BuyerId { get; set; }

        /// <summary>
        /// Navigation property to buyer
        /// </summary>
        public User Buyer { get; set; } = null!;

        /// <summary>
        /// Foreign key to seller restaurant
        /// </summary>
        public Guid SellerId { get; set; }

        /// <summary>
        /// Navigation property to seller
        /// </summary>
        public Restaurant Seller { get; set; } = null!;

        /// <summary>
        /// Subtotal before fees and discounts
        /// </summary>
        public decimal Subtotal { get; set; }

        /// <summary>
        /// Platform commission amount
        /// </summary>
        public decimal PlatformCommission { get; set; }

        /// <summary>
        /// Delivery fee (if applicable)
        /// </summary>
        public decimal DeliveryFee { get; set; }

        /// <summary>
        /// Tax amount
        /// </summary>
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Discount amount applied
        /// </summary>
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Total order amount (Subtotal + Fees - Discount)
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Amount to be paid to seller after commission
        /// </summary>
        public decimal SellerPayoutAmount { get; set; }

        /// <summary>
        /// Currency code (ISO 4217)
        /// </summary>
        [MaxLength(3)]
        public string Currency { get; set; } = "USD";

        /// <summary>
        /// Delivery method: Pickup or Delivery
        /// </summary>
        [MaxLength(20)]
        public string DeliveryMethod { get; set; } = "Pickup";

        /// <summary>
        /// Delivery address (if delivery selected)
        /// </summary>
        [MaxLength(1000)]
        public string? DeliveryAddress { get; set; }

        /// <summary>
        /// Delivery latitude
        /// </summary>
        public double? DeliveryLatitude { get; set; }

        /// <summary>
        /// Delivery longitude
        /// </summary>
        public double? DeliveryLongitude { get; set; }

        /// <summary>
        /// Special instructions for delivery/pickup
        /// </summary>
        [MaxLength(1000)]
        public string? SpecialInstructions { get; set; }

        /// <summary>
        /// Requested pickup/delivery time
        /// </summary>
        public DateTime? RequestedTime { get; set; }

        /// <summary>
        /// Actual pickup/delivery time
        /// </summary>
        public DateTime? ActualTime { get; set; }

        /// <summary>
        /// Cancellation reason (if cancelled)
        /// </summary>
        [MaxLength(1000)]
        public string? CancellationReason { get; set; }

        /// <summary>
        /// Who cancelled the order (Buyer, Seller, System)
        /// </summary>
        [MaxLength(50)]
        public string? CancelledBy { get; set; }

        /// <summary>
        /// When order was cancelled
        /// </summary>
        public DateTime? CancelledAt { get; set; }

        /// <summary>
        /// Dispute reason (if disputed)
        /// </summary>
        [MaxLength(2000)]
        public string? DisputeReason { get; set; }

        /// <summary>
        /// Dispute resolution notes
        /// </summary>
        [MaxLength(2000)]
        public string? DisputeResolution { get; set; }

        /// <summary>
        /// ID of admin who resolved the dispute
        /// </summary>
        public Guid? DisputeResolvedBy { get; set; }

        /// <summary>
        /// When dispute was resolved
        /// </summary>
        public DateTime? DisputeResolvedAt { get; set; }

        /// <summary>
        /// Refund amount (if any)
        /// </summary>
        public decimal? RefundAmount { get; set; }

        /// <summary>
        /// Refund reason
        /// </summary>
        [MaxLength(1000)]
        public string? RefundReason { get; set; }

        /// <summary>
        /// When refund was processed
        /// </summary>
        public DateTime? RefundedAt { get; set; }

        /// <summary>
        /// When buyer confirmed receipt
        /// </summary>
        public DateTime? BuyerConfirmedAt { get; set; }

        /// <summary>
        /// When seller confirmed order
        /// </summary>
        public DateTime? SellerConfirmedAt { get; set; }

        /// <summary>
        /// IP address of buyer for fraud detection
        /// </summary>
        [MaxLength(50)]
        public string? BuyerIpAddress { get; set; }

        /// <summary>
        /// Notes for internal use
        /// </summary>
        [MaxLength(2000)]
        public string? InternalNotes { get; set; }

        /// <summary>
        /// When order was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When order was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Soft delete flag
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
        public Review? Review { get; set; }

        /// <summary>
        /// Check if order can be cancelled
        /// </summary>
        public bool CanCancel => Status == OrderStatus.PendingPayment || 
                                  Status == OrderStatus.Paid || 
                                  Status == OrderStatus.Confirmed;

        /// <summary>
        /// Check if order is in a final state
        /// </summary>
        public bool IsFinalState => Status == OrderStatus.Completed || 
                                     Status == OrderStatus.Cancelled || 
                                     Status == OrderStatus.Resolved;

        /// <summary>
        /// Check if payment has been captured
        /// </summary>
        public bool IsPaid => Status >= OrderStatus.Paid;

        /// <summary>
        /// Calculate total items in order
        /// </summary>
        public int TotalItems => OrderItems?.Sum(oi => (int)oi.Quantity) ?? 0;
    }
}
