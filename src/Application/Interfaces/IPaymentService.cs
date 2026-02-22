using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for payment processing.
    /// Business Context: Financial transactions with escrow and payout management.
    /// </summary>
    public interface IPaymentService
    {
        Task<PaymentDto?> GetByIdAsync(Guid id);
        Task<PaymentDto?> GetByTransactionIdAsync(string transactionId);
        Task<PagedResult<PaymentDto>> GetByOrderAsync(Guid orderId);
        Task<PagedResult<PaymentDto>> GetByUserAsync(Guid userId, PaymentFilterRequest filter);
        Task<PagedResult<PaymentDto>> GetByRestaurantAsync(Guid restaurantId, PaymentFilterRequest filter);
        Task<PaymentDto> CapturePaymentAsync(Guid orderId, CapturePaymentRequest request);
        Task<PaymentDto> ReleaseToSellerAsync(Guid orderId, Guid adminId);
        Task<PaymentDto> ProcessRefundAsync(Guid orderId, decimal amount, string reason);
        Task<PaymentDto> ProcessPayoutAsync(Guid restaurantId, decimal amount);
        Task<FinancialSummaryDto> GetFinancialSummaryAsync(DateTime startDate, DateTime endDate);
        Task<CommissionReportDto> GetCommissionReportAsync(DateTime startDate, DateTime endDate);
    }
}
