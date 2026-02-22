using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace RestaurantWasteSolution.API.Controllers
{
    /// <summary>
    /// Admin controller - Dashboard, audits, and system management.
    /// </summary>
    [ApiController]
    [Route("api/admin")]
    [Produces("application/json")]
    // [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAuditService _auditService;
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;
        private readonly IRestaurantService _restaurantService;

        public AdminController(
            IAuditService auditService,
            IPaymentService paymentService,
            IOrderService orderService,
            IUserService userService,
            IRestaurantService restaurantService)
        {
            _auditService = auditService;
            _paymentService = paymentService;
            _orderService = orderService;
            _userService = userService;
            _restaurantService = restaurantService;
        }

        // ==================== DASHBOARD ====================

        /// <summary>
        /// GET /api/admin/dashboard - Get dashboard summary.
        /// </summary>
        [HttpGet("dashboard")]
        [SwaggerOperation(Summary = "Dashboard", Description = "Get admin dashboard summary")]
        public async Task<ActionResult<DashboardDto>> Dashboard()
        {
            var today = DateTime.UtcNow.Date;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            // This would be implemented with actual service calls
            var dashboard = new DashboardDto
            {
                Date = today,
                TotalUsers = 0, // await _userService.CountAsync();
                TotalRestaurants = 0, // await _restaurantService.CountAsync();
                TotalOrders = 0, // await _orderService.CountAsync();
                TodayOrders = 0,
                TodayRevenue = 0,
                PendingVerifications = 0,
                PendingModerations = 0,
                ActiveDisputes = 0
            };

            return Ok(dashboard);
        }

        // ==================== AUDIT LOGS ====================

        /// <summary>
        /// GET /api/admin/audits - Get audit logs.
        /// </summary>
        [HttpGet("audits")]
        [SwaggerOperation(Summary = "Audit logs", Description = "Get system audit logs")]
        public async Task<ActionResult<PagedResult<AuditLogDto>>> Audits([FromQuery] AuditFilterRequest filter)
        {
            var logs = await _auditService.GetAllAsync(filter);
            return Ok(logs);
        }

        /// <summary>
        /// GET /api/admin/audits/user/{userId} - Get user audit logs.
        /// </summary>
        [HttpGet("audits/user/{userId:guid}")]
        [SwaggerOperation(Summary = "User audits", Description = "Get audit logs for specific user")]
        public async Task<ActionResult<PagedResult<AuditLogDto>>> UserAudits(Guid userId, [FromQuery] PaginationRequest pagination)
        {
            var logs = await _auditService.GetByUserAsync(userId, pagination);
            return Ok(logs);
        }

        /// <summary>
        /// GET /api/admin/audits/entity/{type}/{id} - Get entity audit logs.
        /// </summary>
        [HttpGet("audits/entity/{type}/{id:guid}")]
        [SwaggerOperation(Summary = "Entity audits", Description = "Get audit logs for specific entity")]
        public async Task<ActionResult<PagedResult<AuditLogDto>>> EntityAudits(string type, Guid id)
        {
            var logs = await _auditService.GetByEntityAsync(type, id);
            return Ok(logs);
        }

        /// <summary>
        /// GET /api/admin/audits/stats - Get audit statistics.
        /// </summary>
        [HttpGet("audits/stats")]
        [SwaggerOperation(Summary = "Audit stats", Description = "Get audit statistics for date range")]
        public async Task<ActionResult<AuditStatsDto>> AuditStats([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var stats = await _auditService.GetStatsAsync(from, to);
            return Ok(stats);
        }

        // ==================== FINANCIAL ====================

        /// <summary>
        /// GET /api/admin/financial/summary - Get financial summary.
        /// </summary>
        [HttpGet("financial/summary")]
        [SwaggerOperation(Summary = "Financial summary", Description = "Get financial summary for date range")]
        public async Task<ActionResult<FinancialSummaryDto>> FinancialSummary([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var summary = await _paymentService.GetFinancialSummaryAsync(from, to);
            return Ok(summary);
        }

        /// <summary>
        /// GET /api/admin/financial/commissions - Get commission report.
        /// </summary>
        [HttpGet("financial/commissions")]
        [SwaggerOperation(Summary = "Commissions", Description = "Get commission report for date range")]
        public async Task<ActionResult<CommissionReportDto>> CommissionReport([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var report = await _paymentService.GetCommissionReportAsync(from, to);
            return Ok(report);
        }

        /// <summary>
        /// GET /api/admin/financial/payments - List all payments.
        /// </summary>
        [HttpGet("financial/payments")]
        [SwaggerOperation(Summary = "Payments", Description = "Get all payments with filters")]
        public async Task<ActionResult<PagedResult<PaymentDto>>> Payments([FromQuery] PaymentFilterRequest filter)
        {
            // This would need a method in IPaymentService to get all payments
            // For now, returning empty result
            return Ok(new PagedResult<PaymentDto>());
        }

        // ==================== USER MANAGEMENT ====================

        /// <summary>
        /// PATCH /api/admin/users/{id}/ban - Ban user.
        /// </summary>
        [HttpPatch("users/{id:guid}/ban")]
        [SwaggerOperation(Summary = "Ban user", Description = "Ban user account")]
        public async Task<IActionResult> BanUser(Guid id, [FromBody] BanRequest request)
        {
            var success = await _userService.UpdateStatusAsync(id, AccountStatus.Banned, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "User banned" });
        }

        /// <summary>
        /// PATCH /api/admin/users/{id}/unban - Unban user.
        /// </summary>
        [HttpPatch("users/{id:guid}/unban")]
        [SwaggerOperation(Summary = "Unban user", Description = "Unban user account")]
        public async Task<IActionResult> UnbanUser(Guid id)
        {
            var success = await _userService.UpdateStatusAsync(id, AccountStatus.Active, "Unbanned by admin");
            if (!success) return NotFound();
            return Ok(new { message = "User unbanned" });
        }

        // ==================== SYSTEM ====================

        /// <summary>
        /// GET /api/admin/health - System health check.
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Health check", Description = "Check system health status")]
        public IActionResult Health()
        {
            return Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0"
            });
        }
    }

    public class DashboardDto
    {
        public DateTime Date { get; set; }
        public int TotalUsers { get; set; }
        public int TotalRestaurants { get; set; }
        public int TotalOrders { get; set; }
        public int TodayOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public int PendingVerifications { get; set; }
        public int PendingModerations { get; set; }
        public int ActiveDisputes { get; set; }
    }

    public class BanRequest
    {
        public string Reason { get; set; } = string.Empty;
    }
}
