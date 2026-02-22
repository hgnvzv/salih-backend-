using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace RestaurantWasteSolution.API.Controllers
{
    /// <summary>
    /// Orders controller - Full lifecycle management for purchases.
    /// </summary>
    [ApiController]
    [Route("api/orders")]
    [Produces("application/json")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        // ==================== BUYER ENDPOINTS ====================

        /// <summary>
        /// GET /api/orders/my - Get my orders as buyer.
        /// </summary>
        [HttpGet("my")]
        [Authorize(Roles = "Buyer,Restaurant,Admin")]
        [SwaggerOperation(Summary = "My orders", Description = "Get current user's orders")]
        public async Task<ActionResult<PagedResult<OrderDto>>> MyOrders([FromQuery] OrderFilterRequest filter)
        {
            var buyerId = GetCurrentUserId();
            var orders = await _orderService.GetByBuyerAsync(buyerId, filter);
            return Ok(orders);
        }

        /// <summary>
        /// POST /api/orders - Create new order.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Buyer,Restaurant,Admin")]
        [SwaggerOperation(Summary = "Create order", Description = "Place new order")]
        public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request)
        {
            var buyerId = GetCurrentUserId();
            var order = await _orderService.CreateAsync(request, buyerId);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        /// <summary>
        /// GET /api/orders/{id} - Get order details.
        /// </summary>
        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Get order", Description = "Get order by ID")]
        public async Task<ActionResult<OrderDto>> Get(Guid id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();
            
            // Verify user has access to this order
            var userId = GetCurrentUserId();
            if (order.BuyerId != userId && order.SellerId != userId && !User.IsInRole("Admin"))
                return Forbid();
            
            return Ok(order);
        }

        /// <summary>
        /// POST /api/orders/{id}/pay - Process payment.
        /// </summary>
        [HttpPost("{id:guid}/pay")]
        [Authorize(Roles = "Buyer,Admin")]
        [SwaggerOperation(Summary = "Pay", Description = "Process order payment")]
        public async Task<IActionResult> Pay(Guid id, [FromBody] ProcessPaymentRequest request)
        {
            var success = await _orderService.ProcessPaymentAsync(id, request);
            if (!success) return NotFound();
            return Ok(new { message = "Payment processed" });
        }

        /// <summary>
        /// POST /api/orders/{id}/confirm-receipt - Confirm order received.
        /// </summary>
        [HttpPost("{id:guid}/confirm-receipt")]
        [Authorize(Roles = "Buyer,Admin")]
        [SwaggerOperation(Summary = "Confirm receipt", Description = "Confirm order received by buyer")]
        public async Task<IActionResult> ConfirmReceipt(Guid id)
        {
            var buyerId = GetCurrentUserId();
            var success = await _orderService.ConfirmReceiptAsync(id, buyerId);
            if (!success) return NotFound();
            return Ok(new { message = "Receipt confirmed" });
        }

        /// <summary>
        /// POST /api/orders/{id}/cancel - Request cancellation.
        /// </summary>
        [HttpPost("{id:guid}/cancel")]
        [Authorize(Roles = "Buyer,Restaurant,Admin")]
        [SwaggerOperation(Summary = "Cancel", Description = "Cancel order")]
        public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelRequest request)
        {
            var userId = GetCurrentUserId();
            var success = await _orderService.CancelAsync(id, userId, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Order cancelled" });
        }

        /// <summary>
        /// POST /api/orders/{id}/dispute - Raise dispute.
        /// </summary>
        [HttpPost("{id:guid}/dispute")]
        [Authorize(Roles = "Buyer,Admin")]
        [SwaggerOperation(Summary = "Dispute", Description = "Raise order dispute")]
        public async Task<IActionResult> Dispute(Guid id, [FromBody] DisputeRequest request)
        {
            var buyerId = GetCurrentUserId();
            var success = await _orderService.RaiseDisputeAsync(id, buyerId, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Dispute raised" });
        }

        // ==================== SELLER ENDPOINTS ====================

        /// <summary>
        /// GET /api/orders/sales - Get my sales as seller.
        /// </summary>
        [HttpGet("sales")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "My sales", Description = "Get current restaurant's sales")]
        public async Task<ActionResult<PagedResult<OrderDto>>> MySales([FromQuery] OrderFilterRequest filter)
        {
            var sellerId = GetCurrentRestaurantId();
            var orders = await _orderService.GetBySellerAsync(sellerId, filter);
            return Ok(orders);
        }

        /// <summary>
        /// POST /api/orders/{id}/confirm - Confirm order.
        /// </summary>
        [HttpPost("{id:guid}/confirm")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Confirm", Description = "Confirm and accept order")]
        public async Task<IActionResult> Confirm(Guid id)
        {
            var sellerId = GetCurrentRestaurantId();
            var success = await _orderService.ConfirmAsync(id, sellerId);
            if (!success) return NotFound();
            return Ok(new { message = "Order confirmed" });
        }

        /// <summary>
        /// POST /api/orders/{id}/ready - Mark ready for pickup.
        /// </summary>
        [HttpPost("{id:guid}/ready")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Ready", Description = "Mark order ready for pickup")]
        public async Task<IActionResult> Ready(Guid id)
        {
            var sellerId = GetCurrentRestaurantId();
            var success = await _orderService.MarkReadyForPickupAsync(id, sellerId);
            if (!success) return NotFound();
            return Ok(new { message = "Order ready for pickup" });
        }

        /// <summary>
        /// POST /api/orders/{id}/transit - Mark in transit.
        /// </summary>
        [HttpPost("{id:guid}/transit")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Transit", Description = "Mark order in transit")]
        public async Task<IActionResult> Transit(Guid id, [FromBody] TransitRequest? request)
        {
            var sellerId = GetCurrentRestaurantId();
            var success = await _orderService.MarkInTransitAsync(id, sellerId, request?.TrackingInfo);
            if (!success) return NotFound();
            return Ok(new { message = "Order in transit" });
        }

        /// <summary>
        /// POST /api/orders/{id}/delivered - Mark delivered.
        /// </summary>
        [HttpPost("{id:guid}/delivered")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Delivered", Description = "Mark order as delivered")]
        public async Task<IActionResult> Delivered(Guid id)
        {
            var sellerId = GetCurrentRestaurantId();
            var success = await _orderService.MarkDeliveredAsync(id, sellerId);
            if (!success) return NotFound();
            return Ok(new { message = "Order delivered" });
        }

        // ==================== ADMIN ENDPOINTS ====================

        /// <summary>
        /// GET /api/orders - List all orders (Admin).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "All orders", Description = "Get all orders (Admin only)")]
        public async Task<ActionResult<PagedResult<OrderDto>>> All([FromQuery] OrderFilterRequest filter)
        {
            var orders = await _orderService.GetAllAsync(filter);
            return Ok(orders);
        }

        /// <summary>
        /// GET /api/orders/{id}/history - Get status history.
        /// </summary>
        [HttpGet("{id:guid}/history")]
        [SwaggerOperation(Summary = "History", Description = "Get order status history")]
        public async Task<ActionResult<OrderStatusHistoryDto[]>> History(Guid id)
        {
            var history = await _orderService.GetStatusHistoryAsync(id);
            return Ok(history);
        }

        /// <summary>
        /// POST /api/orders/{id}/resolve - Resolve dispute.
        /// </summary>
        [HttpPost("{id:guid}/resolve")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Resolve", Description = "Resolve order dispute")]
        public async Task<IActionResult> Resolve(Guid id, [FromBody] ResolveRequest request)
        {
            var adminId = GetCurrentUserId();
            var success = await _orderService.ResolveDisputeAsync(id, adminId, request.Resolution, request.RefundAmount);
            if (!success) return NotFound();
            return Ok(new { message = "Dispute resolved" });
        }

        /// <summary>
        /// POST /api/orders/{id}/refund - Process refund.
        /// </summary>
        [HttpPost("{id:guid}/refund")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Refund", Description = "Process order refund")]
        public async Task<IActionResult> Refund(Guid id, [FromBody] RefundRequest request)
        {
            var success = await _orderService.ProcessRefundAsync(id, request.Amount, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Refund processed" });
        }

        /// <summary>
        /// GET /api/orders/stats - Get order statistics.
        /// </summary>
        [HttpGet("stats")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Stats", Description = "Get order statistics")]
        public async Task<ActionResult<OrderStatsDto>> Stats([FromQuery] Guid? restaurantId)
        {
            var stats = await _orderService.GetStatsAsync(restaurantId);
            return Ok(stats);
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userIdClaim!);
        }

        private Guid GetCurrentRestaurantId()
        {
            var restaurantIdClaim = User.FindFirst("RestaurantId")?.Value;
            if (restaurantIdClaim == null)
                throw new InvalidOperationException("User is not associated with a restaurant");
            return Guid.Parse(restaurantIdClaim);
        }
    }

    public class CancelRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class DisputeRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class TransitRequest
    {
        public string? TrackingInfo { get; set; }
    }

    public class ResolveRequest
    {
        public string Resolution { get; set; } = string.Empty;
        public decimal? RefundAmount { get; set; }
    }

    public class RefundRequest
    {
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
