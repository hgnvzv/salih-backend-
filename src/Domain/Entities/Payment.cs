using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Payment transaction entity for financial tracking.
    /// Business Rule: All financial transactions are immutable once recorded.
    /// Compliance: Full audit trail for accounting and tax purposes.
    /// </summary>
    public class Payment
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
        /// Payment transaction ID from payment processor
        /// </summary>
        [MaxLength(100)]
        public string? TransactionId { get; set; }

        /// <summary>
        /// Type of payment: OrderPayment, Refund, Payout, Commission
        /// </summary>
        [Required, MaxLength(50)]
        public string PaymentType { get; set; } = "OrderPayment";

        /// <summary>
        /// Current payment status
        /// </summary>
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>
        /// Payment amount
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency code
        /// </summary>
        [MaxLength(3)]
        public string Currency { get; set; } = "USD";

        /// <summary>
        /// Payment method: CreditCard, DebitCard, BankTransfer, Wallet, Cash
        /// </summary>
        [MaxLength(50)]
        public string? PaymentMethod { get; set; }

        /// <summary>
        /// Last 4 digits of card (if card payment)
        /// </summary>
        [MaxLength(4)]
        public string? CardLastFour { get; set; }

        /// <summary>
        /// Card brand (Visa, Mastercard, etc.)
        /// </summary>
        [MaxLength(50)]
        public string? CardBrand { get; set; }

        /// <summary>
        /// ID of user who made the payment
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// User who made the payment
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// ID of restaurant receiving payment (for payouts)
        /// </summary>
        public Guid? RestaurantId { get; set; }

        /// <summary>
        /// Restaurant receiving payment
        /// </summary>
        public Restaurant? Restaurant { get; set; }

        /// <summary>
        /// Payment processor response code
        /// </summary>
        [MaxLength(100)]
        public string? ProcessorResponseCode { get; set; }

        /// <summary>
        /// Payment processor response message
        /// </summary>
        [MaxLength(500)]
        public string? ProcessorResponseMessage { get; set; }

        /// <summary>
        /// Raw payment processor response (JSON)
        /// </summary>
        public string? ProcessorRawResponse { get; set; }

        /// <summary>
        /// When payment was captured
        /// </summary>
        public DateTime? CapturedAt { get; set; }

        /// <summary>
        /// When payment was released from escrow
        /// </summary>
        public DateTime? ReleasedAt { get; set; }

        /// <summary>
        /// When refund was processed (if applicable)
        /// </summary>
        public DateTime? RefundedAt { get; set; }

        /// <summary>
        /// Refund reason
        /// </summary>
        [MaxLength(1000)]
        public string? RefundReason { get; set; }

        /// <summary>
        /// Platform fee portion (for payouts)
        /// </summary>
        public decimal? PlatformFee { get; set; }

        /// <summary>
        /// Net amount after fees (for payouts)
        /// </summary>
        public decimal? NetAmount { get; set; }

        /// <summary>
        /// When payment was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When payment record was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// IP address for fraud detection
        /// </summary>
        [MaxLength(50)]
        public string? IpAddress { get; set; }
    }
}
