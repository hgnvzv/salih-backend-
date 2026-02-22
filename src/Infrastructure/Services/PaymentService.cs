using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public PaymentService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<PaymentDto?> GetByIdAsync(Guid id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id, p => p.User, p => p.Restaurant);
            return payment == null ? null : MapToDto(payment);
        }

        public async Task<PaymentDto?> GetByTransactionIdAsync(string transactionId)
        {
            var payments = await _unitOfWork.Payments.GetAllAsync(p => p.TransactionId == transactionId, p => p.User, p => p.Restaurant);
            var payment = payments.FirstOrDefault();
            return payment == null ? null : MapToDto(payment);
        }

        public async Task<PagedResult<PaymentDto>> GetByOrderAsync(Guid orderId)
        {
            var query = _unitOfWork.Payments.Query().Where(p => p.OrderId == orderId);
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip(0).Take(100)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return new PagedResult<PaymentDto> { Items = items, PageNumber = 1, PageSize = items.Count, TotalCount = totalCount };
        }

        public async Task<PagedResult<PaymentDto>> GetByUserAsync(Guid userId, PaymentFilterRequest filter)
        {
            var query = _unitOfWork.Payments.Query().Where(p => p.UserId == userId);
            if (filter.Status.HasValue) query = query.Where(p => p.Status == filter.Status.Value);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return new PagedResult<PaymentDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<PaymentDto>> GetByRestaurantAsync(Guid restaurantId, PaymentFilterRequest filter)
        {
            var query = _unitOfWork.Payments.Query().Where(p => p.RestaurantId == restaurantId);
            if (filter.Status.HasValue) query = query.Where(p => p.Status == filter.Status.Value);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return new PagedResult<PaymentDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PaymentDto> CapturePaymentAsync(Guid orderId, CapturePaymentRequest request)
        {
            var payment = new Payment
            {
                OrderId = orderId,
                PaymentType = "OrderPayment",
                Status = PaymentStatus.Captured,
                PaymentMethod = request.PaymentMethod,
                TransactionId = request.TransactionReference,
                ProcessorRawResponse = request.ProcessorResponse,
                CapturedAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(payment);
            return MapToDto(payment);
        }

        public async Task<PaymentDto> ReleaseToSellerAsync(Guid orderId, Guid adminId)
        {
            var payments = await _unitOfWork.Payments.GetAllAsync(p => p.OrderId == orderId && p.Status == PaymentStatus.InEscrow);
            var payment = payments.FirstOrDefault();
            
            if (payment == null) throw new InvalidOperationException("No payment in escrow found");

            payment.Status = PaymentStatus.Released;
            payment.ReleasedAt = DateTime.UtcNow;
            payment.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Payments.UpdateAsync(payment);
            return MapToDto(payment);
        }

        public async Task<PaymentDto> ProcessRefundAsync(Guid orderId, decimal amount, string reason)
        {
            var payment = new Payment
            {
                OrderId = orderId,
                PaymentType = "Refund",
                Status = PaymentStatus.Refunded,
                Amount = amount,
                RefundReason = reason,
                RefundedAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(payment);
            return MapToDto(payment);
        }

        public async Task<PaymentDto> ProcessPayoutAsync(Guid restaurantId, decimal amount)
        {
            var commissionRate = GetCommissionRate(restaurantId);
            var platformFee = amount * commissionRate;
            var netAmount = amount - platformFee;

            var payment = new Payment
            {
                RestaurantId = restaurantId,
                PaymentType = "Payout",
                Status = PaymentStatus.Released,
                Amount = amount,
                PlatformFee = platformFee,
                NetAmount = netAmount,
                ReleasedAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(payment);
            return MapToDto(payment);
        }

        public async Task<FinancialSummaryDto> GetFinancialSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var payments = await _unitOfWork.Payments.GetAllAsync(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate);
            var paymentList = payments.ToList();

            return new FinancialSummaryDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalPaymentsCaptured = paymentList.Where(p => p.PaymentType == "OrderPayment" && p.Status == PaymentStatus.Captured).Sum(p => p.Amount),
                TotalRefundsProcessed = paymentList.Where(p => p.PaymentType == "Refund").Sum(p => p.Amount),
                TotalPayoutsToRestaurants = paymentList.Where(p => p.PaymentType == "Payout").Sum(p => p.NetAmount ?? 0),
                TotalCommissionEarned = paymentList.Where(p => p.PlatformFee.HasValue).Sum(p => p.PlatformFee.Value),
                NetRevenue = paymentList.Where(p => p.PaymentType == "OrderPayment" && p.Status == PaymentStatus.Captured).Sum(p => p.Amount) - 
                            paymentList.Where(p => p.PaymentType == "Refund").Sum(p => p.Amount),
                TotalTransactions = paymentList.Count,
                SuccessfulTransactions = paymentList.Count(p => p.Status == PaymentStatus.Captured || p.Status == PaymentStatus.Released),
                FailedTransactions = paymentList.Count(p => p.Status == PaymentStatus.Failed)
            };
        }

        public async Task<CommissionReportDto> GetCommissionReportAsync(DateTime startDate, DateTime endDate)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && o.Status == OrderStatus.Completed);
            var orderList = orders.ToList();

            var byTier = orderList
                .GroupBy(o => o.Seller?.PremiumTier ?? PremiumTier.Free)
                .Select(g => new CommissionByTierDto
                {
                    Tier = g.Key,
                    TierName = g.Key.ToString(),
                    CommissionRate = GetTierRate(g.Key),
                    OrderCount = g.Count(),
                    TotalCommission = g.Sum(o => o.PlatformCommission)
                })
                .ToList();

            var topRestaurants = orderList
                .GroupBy(o => o.SellerId)
                .Select(g => new CommissionByRestaurantDto
                {
                    RestaurantId = g.Key,
                    RestaurantName = g.First().Seller?.BusinessName ?? "Unknown",
                    OrderCount = g.Count(),
                    TotalCommission = g.Sum(o => o.PlatformCommission)
                })
                .OrderByDescending(r => r.TotalCommission)
                .Take(10)
                .ToList();

            return new CommissionReportDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalCommission = orderList.Sum(o => o.PlatformCommission),
                ByTier = byTier,
                TopRestaurants = topRestaurants
            };
        }

        private decimal GetCommissionRate(Guid restaurantId)
        {
            var restaurant = _unitOfWork.Restaurants.GetByIdAsync(restaurantId).Result;
            return restaurant?.GetCommissionRate() ?? 0.15m;
        }

        private decimal GetTierRate(PremiumTier tier)
        {
            return tier switch
            {
                PremiumTier.Platinum => 0.05m,
                PremiumTier.Gold => 0.08m,
                PremiumTier.Silver => 0.12m,
                _ => 0.15m
            };
        }

        private static PaymentDto MapToDto(Payment p)
        {
            return new PaymentDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                TransactionId = p.TransactionId,
                PaymentType = p.PaymentType,
                Status = p.Status,
                Amount = p.Amount,
                Currency = p.Currency,
                PaymentMethod = p.PaymentMethod,
                CardLastFour = p.CardLastFour,
                CardBrand = p.CardBrand,
                UserId = p.UserId,
                UserName = p.User?.FullName,
                RestaurantId = p.RestaurantId,
                RestaurantName = p.Restaurant?.BusinessName,
                CapturedAt = p.CapturedAt,
                ReleasedAt = p.ReleasedAt,
                RefundedAt = p.RefundedAt,
                RefundReason = p.RefundReason,
                PlatformFee = p.PlatformFee,
                NetAmount = p.NetAmount,
                CreatedAt = p.CreatedAt
            };
        }
    }
}
