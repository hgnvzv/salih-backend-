using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// Payment data transfer object.
    /// </summary>
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string? TransactionId { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public string? CardLastFour { get; set; }
        public string? CardBrand { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public Guid? RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        public DateTime? CapturedAt { get; set; }
        public DateTime? ReleasedAt { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string? RefundReason { get; set; }
        public decimal? PlatformFee { get; set; }
        public decimal? NetAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Capture payment request.
    /// </summary>
    public class CapturePaymentRequest
    {
        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? TransactionReference { get; set; }

        [MaxLength(500)]
        public string? ProcessorResponse { get; set; }
    }

    /// <summary>
    /// Payment filter request.
    /// </summary>
    public class PaymentFilterRequest : PaginationRequest
    {
        public PaymentStatus? Status { get; set; }
        public string? PaymentType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    /// <summary>
    /// Financial summary DTO.
    /// </summary>
    public class FinancialSummaryDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPaymentsCaptured { get; set; }
        public decimal TotalRefundsProcessed { get; set; }
        public decimal TotalPayoutsToRestaurants { get; set; }
        public decimal TotalCommissionEarned { get; set; }
        public decimal NetRevenue { get; set; }
        public int TotalTransactions { get; set; }
        public int SuccessfulTransactions { get; set; }
        public int FailedTransactions { get; set; }
    }

    /// <summary>
    /// Commission report DTO.
    /// </summary>
    public class CommissionReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalCommission { get; set; }
        public List<CommissionByTierDto> ByTier { get; set; } = new();
        public List<CommissionByRestaurantDto> TopRestaurants { get; set; } = new();
    }

    public class CommissionByTierDto
    {
        public PremiumTier Tier { get; set; }
        public string TierName { get; set; } = string.Empty;
        public decimal CommissionRate { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalCommission { get; set; }
    }

    public class CommissionByRestaurantDto
    {
        public Guid RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal TotalCommission { get; set; }
    }
}
