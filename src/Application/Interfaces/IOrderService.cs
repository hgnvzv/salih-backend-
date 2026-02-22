using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for order management.
    /// Business Context: Order lifecycle with escrow-like payment handling and dispute resolution.
    /// </summary>
    public interface IOrderService
    {
        Task<OrderDto?> GetByIdAsync(Guid id);
        Task<OrderDto?> GetByOrderNumberAsync(string orderNumber);
        Task<PagedResult<OrderDto>> GetByBuyerAsync(Guid buyerId, OrderFilterRequest filter);
        Task<PagedResult<OrderDto>> GetBySellerAsync(Guid sellerId, OrderFilterRequest filter);
        Task<PagedResult<OrderDto>> GetAllAsync(OrderFilterRequest filter);
        Task<OrderDto> CreateAsync(CreateOrderRequest request, Guid buyerId);
        Task<bool> ProcessPaymentAsync(Guid orderId, ProcessPaymentRequest request);
        Task<bool> ConfirmAsync(Guid orderId, Guid sellerId);
        Task<bool> MarkReadyForPickupAsync(Guid orderId, Guid sellerId);
        Task<bool> MarkInTransitAsync(Guid orderId, Guid sellerId, string? trackingInfo);
        Task<bool> MarkDeliveredAsync(Guid orderId, Guid sellerId);
        Task<bool> ConfirmReceiptAsync(Guid orderId, Guid buyerId);
        Task<bool> RequestCancellationAsync(Guid orderId, Guid userId, string reason);
        Task<bool> CancelAsync(Guid orderId, Guid userId, string reason);
        Task<bool> RaiseDisputeAsync(Guid orderId, Guid buyerId, string reason);
        Task<bool> ResolveDisputeAsync(Guid orderId, Guid adminId, string resolution, decimal? refundAmount);
        Task<bool> ProcessRefundAsync(Guid orderId, decimal amount, string reason);
        Task<OrderStatusHistoryDto[]> GetStatusHistoryAsync(Guid orderId);
        Task<OrderStatsDto> GetStatsAsync(Guid? restaurantId = null);
    }
}
