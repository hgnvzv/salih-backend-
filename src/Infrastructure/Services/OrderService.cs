using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public OrderService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<OrderDto?> GetByIdAsync(Guid id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id, o => o.Buyer, o => o.Seller, o => o.OrderItems);
            return order == null ? null : MapToDto(order);
        }

        public async Task<OrderDto?> GetByOrderNumberAsync(string orderNumber)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync(o => o.OrderNumber == orderNumber, o => o.Buyer, o => o.Seller, o => o.OrderItems);
            var order = orders.FirstOrDefault();
            return order == null ? null : MapToDto(order);
        }

        public async Task<PagedResult<OrderDto>> GetByBuyerAsync(Guid buyerId, OrderFilterRequest filter)
        {
            var query = _unitOfWork.Orders.Query()
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Where(o => o.BuyerId == buyerId);
            
            if (filter.Status.HasValue)
                query = query.Where(o => o.Status == filter.Status.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => MapToDto(o))
                .ToListAsync();

            return new PagedResult<OrderDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<OrderDto>> GetBySellerAsync(Guid sellerId, OrderFilterRequest filter)
        {
            var query = _unitOfWork.Orders.Query()
                .Include(o => o.Buyer)
                .Include(o => o.Seller)
                .Where(o => o.SellerId == sellerId);
            
            if (filter.Status.HasValue)
                query = query.Where(o => o.Status == filter.Status.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => MapToDto(o))
                .ToListAsync();

            return new PagedResult<OrderDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<OrderDto>> GetAllAsync(OrderFilterRequest filter)
        {
            var query = _unitOfWork.Orders.Query();
            query = query.Include(o => o.Buyer).Include(o => o.Seller);
            
            if (filter.Status.HasValue)
                query = query.Where(o => o.Status == filter.Status.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => MapToDto(o))
                .ToListAsync();

            return new PagedResult<OrderDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<OrderDto> CreateAsync(CreateOrderRequest request, Guid buyerId)
        {
            // Generate order number
            var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            
            var order = new Order
            {
                OrderNumber = orderNumber,
                BuyerId = buyerId,
                Status = OrderStatus.PendingPayment,
                DeliveryMethod = request.DeliveryMethod,
                DeliveryAddress = request.DeliveryAddress,
                DeliveryLatitude = request.DeliveryLatitude,
                DeliveryLongitude = request.DeliveryLongitude,
                SpecialInstructions = request.SpecialInstructions,
                RequestedTime = request.RequestedTime
            };

            // Calculate totals from items
            decimal subtotal = 0;
            foreach (var item in request.Items)
            {
                var listing = await _unitOfWork.Listings.GetByIdAsync(item.ListingId);
                if (listing == null) continue;

                var orderItem = new OrderItem
                {
                    ListingId = item.ListingId,
                    ListingTitle = listing.Title,
                    ListingType = (int)listing.Type,
                    Quantity = item.Quantity,
                    Unit = listing.Unit,
                    UnitPrice = listing.CurrentPrice,
                    TotalPrice = item.Quantity * listing.CurrentPrice
                };

                subtotal += orderItem.TotalPrice;
                order.OrderItems.Add(orderItem);
                order.SellerId = listing.RestaurantId;
            }

            order.Subtotal = subtotal;
            order.TotalAmount = subtotal; // Simplified - add tax, delivery later

            await _unitOfWork.Orders.AddAsync(order);
            return MapToDto(order);
        }

        public async Task<bool> ProcessPaymentAsync(Guid orderId, ProcessPaymentRequest request)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            order.Status = OrderStatus.Paid;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> ConfirmAsync(Guid orderId, Guid sellerId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.SellerId != sellerId) return false;

            order.Status = OrderStatus.Confirmed;
            order.SellerConfirmedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> MarkReadyForPickupAsync(Guid orderId, Guid sellerId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.SellerId != sellerId) return false;

            order.Status = OrderStatus.ReadyForPickup;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> MarkInTransitAsync(Guid orderId, Guid sellerId, string? trackingInfo)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.SellerId != sellerId) return false;

            order.Status = OrderStatus.InTransit;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> MarkDeliveredAsync(Guid orderId, Guid sellerId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.SellerId != sellerId) return false;

            order.Status = OrderStatus.Delivered;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> ConfirmReceiptAsync(Guid orderId, Guid buyerId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.BuyerId != buyerId) return false;

            order.Status = OrderStatus.Completed;
            order.BuyerConfirmedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> RequestCancellationAsync(Guid orderId, Guid userId, string reason)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            order.Status = OrderStatus.CancellationRequested;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> CancelAsync(Guid orderId, Guid userId, string reason)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            order.Status = OrderStatus.Cancelled;
            order.CancellationReason = reason;
            order.CancelledAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> RaiseDisputeAsync(Guid orderId, Guid buyerId, string reason)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.BuyerId != buyerId) return false;

            order.Status = OrderStatus.Disputed;
            order.DisputeReason = reason;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> ResolveDisputeAsync(Guid orderId, Guid adminId, string resolution, decimal? refundAmount)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            order.Status = OrderStatus.Resolved;
            order.DisputeResolution = resolution;
            order.DisputeResolvedBy = adminId;
            order.DisputeResolvedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<bool> ProcessRefundAsync(Guid orderId, decimal amount, string reason)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            order.RefundAmount = amount;
            order.RefundReason = reason;
            order.RefundedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            return true;
        }

        public async Task<OrderStatusHistoryDto[]> GetStatusHistoryAsync(Guid orderId)
        {
            var history = await _unitOfWork.OrderStatusHistories.GetAllAsync(h => h.OrderId == orderId);
            return history.Select(h => new OrderStatusHistoryDto
            {
                Id = h.Id,
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                Reason = h.Reason,
                ChangedByName = h.ChangedByName,
                ChangedAt = h.ChangedAt
            }).ToArray();
        }

        public async Task<OrderStatsDto> GetStatsAsync(Guid? restaurantId = null)
        {
            var orders = restaurantId.HasValue 
                ? await _unitOfWork.Orders.GetAllAsync(o => o.SellerId == restaurantId.Value)
                : await _unitOfWork.Orders.GetAllAsync();

            var orderList = orders.ToList();

            return new OrderStatsDto
            {
                TotalOrders = orderList.Count,
                PendingPayment = orderList.Count(o => o.Status == OrderStatus.PendingPayment),
                Paid = orderList.Count(o => o.Status == OrderStatus.Paid),
                Confirmed = orderList.Count(o => o.Status == OrderStatus.Confirmed),
                InTransit = orderList.Count(o => o.Status == OrderStatus.InTransit),
                Delivered = orderList.Count(o => o.Status == OrderStatus.Delivered),
                Completed = orderList.Count(o => o.Status == OrderStatus.Completed),
                Cancelled = orderList.Count(o => o.Status == OrderStatus.Cancelled),
                Disputed = orderList.Count(o => o.Status == OrderStatus.Disputed),
                TotalRevenue = orderList.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.TotalAmount),
                TotalCommission = orderList.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.PlatformCommission),
                AverageOrderValue = orderList.Any() ? orderList.Average(o => o.TotalAmount) : 0
            };
        }

        private static OrderDto MapToDto(Order o)
        {
            return new OrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                BuyerId = o.BuyerId,
                BuyerName = o.Buyer?.FullName ?? "",
                SellerId = o.SellerId,
                SellerName = o.Seller?.BusinessName ?? "",
                Subtotal = o.Subtotal,
                TotalAmount = o.TotalAmount,
                Currency = o.Currency,
                DeliveryMethod = o.DeliveryMethod,
                CreatedAt = o.CreatedAt,
                CanCancel = o.CanCancel,
                Items = o.OrderItems?.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ListingId = oi.ListingId,
                    ListingTitle = oi.ListingTitle,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice
                }).ToList() ?? new List<OrderItemDto>()
            };
        }
    }
}
