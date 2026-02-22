using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// Order data transfer object.
    /// </summary>
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }

        // Buyer info
        public Guid BuyerId { get; set; }
        public string BuyerName { get; set; } = string.Empty;
        public string BuyerEmail { get; set; } = string.Empty;
        public string BuyerPhone { get; set; } = string.Empty;

        // Seller info
        public Guid SellerId { get; set; }
        public string SellerName { get; set; } = string.Empty;
        public string SellerPhone { get; set; } = string.Empty;

        // Financials
        public decimal Subtotal { get; set; }
        public decimal PlatformCommission { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SellerPayoutAmount { get; set; }
        public string Currency { get; set; } = string.Empty;

        // Delivery info
        public string DeliveryMethod { get; set; } = string.Empty;
        public string? DeliveryAddress { get; set; }
        public double? DeliveryLatitude { get; set; }
        public double? DeliveryLongitude { get; set; }
        public string? SpecialInstructions { get; set; }
        public DateTime? RequestedTime { get; set; }
        public DateTime? ActualTime { get; set; }

        // Timestamps
        public DateTime? SellerConfirmedAt { get; set; }
        public DateTime? BuyerConfirmedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Cancellation/Dispute
        public string? CancellationReason { get; set; }
        public string? CancelledBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? DisputeReason { get; set; }
        public string? DisputeResolution { get; set; }
        public decimal? RefundAmount { get; set; }

        // Items
        public List<OrderItemDto> Items { get; set; } = new();

        // Computed
        public bool CanCancel { get; set; }
        public bool IsFinalState { get; set; }
        public int TotalItems { get; set; }
    }

    /// <summary>
    /// Order item DTO.
    /// </summary>
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ListingId { get; set; }
        public string ListingTitle { get; set; } = string.Empty;
        public string? PrimaryImageUrl { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal SellerPayout { get; set; }
    }

    /// <summary>
    /// Create order request.
    /// </summary>
    public class CreateOrderRequest
    {
        [Required]
        public List<CreateOrderItemRequest> Items { get; set; } = new();

        [Required, MaxLength(20)]
        public string DeliveryMethod { get; set; } = "Pickup"; // Pickup, Delivery

        [MaxLength(1000)]
        public string? DeliveryAddress { get; set; }

        public double? DeliveryLatitude { get; set; }
        public double? DeliveryLongitude { get; set; }

        [MaxLength(1000)]
        public string? SpecialInstructions { get; set; }

        public DateTime? RequestedTime { get; set; }
    }

    /// <summary>
    /// Create order item request.
    /// </summary>
    public class CreateOrderItemRequest
    {
        [Required]
        public Guid ListingId { get; set; }

        [Required, Range(0.01, 100000)]
        public decimal Quantity { get; set; }
    }

    /// <summary>
    /// Process payment request.
    /// </summary>
    public class ProcessPaymentRequest
    {
        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; } = string.Empty; // CreditCard, DebitCard, etc.

        [MaxLength(100)]
        public string? PaymentToken { get; set; } // Token from payment processor

        [MaxLength(500)]
        public string? BillingAddress { get; set; }
    }

    /// <summary>
    /// Order status history DTO.
    /// </summary>
    public class OrderStatusHistoryDto
    {
        public Guid Id { get; set; }
        public OrderStatus FromStatus { get; set; }
        public OrderStatus ToStatus { get; set; }
        public string? Reason { get; set; }
        public string? ChangedByName { get; set; }
        public DateTime ChangedAt { get; set; }
    }

    /// <summary>
    /// Order filter request.
    /// </summary>
    public class OrderFilterRequest : PaginationRequest
    {
        public OrderStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string? SortBy { get; set; } // Newest, Oldest, AmountHigh, AmountLow
    }

    /// <summary>
    /// Order statistics DTO.
    /// </summary>
    public class OrderStatsDto
    {
        public int TotalOrders { get; set; }
        public int PendingPayment { get; set; }
        public int Paid { get; set; }
        public int Confirmed { get; set; }
        public int InTransit { get; set; }
        public int Delivered { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int Disputed { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCommission { get; set; }
        public decimal AverageOrderValue { get; set; }
    }
}
