using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace RestaurantWasteSolution.API.Controllers
{
    /// <summary>
    /// Restaurants controller - CRUD and verification management.
    /// </summary>
    [ApiController]
    [Route("api/restaurants")]
    [Produces("application/json")]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;
        private readonly ILogger<RestaurantsController> _logger;

        public RestaurantsController(IRestaurantService restaurantService, ILogger<RestaurantsController> logger)
        {
            _restaurantService = restaurantService;
            _logger = logger;
        }

        // ==================== PUBLIC ENDPOINTS ====================

        /// <summary>
        /// GET /api/restaurants - List verified restaurants.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "List restaurants", Description = "Get all verified restaurants")]
        public async Task<ActionResult<PagedResult<RestaurantDto>>> List([FromQuery] RestaurantFilterRequest filter)
        {
            var restaurants = await _restaurantService.GetVerifiedAsync(filter);
            return Ok(restaurants);
        }

        /// <summary>
        /// GET /api/restaurants/{id} - Get restaurant details.
        /// </summary>
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Get restaurant", Description = "Get restaurant by ID")]
        [SwaggerResponse(200, "Restaurant found", typeof(RestaurantDto))]
        [SwaggerResponse(404, "Restaurant not found")]
        public async Task<ActionResult<RestaurantDto>> Get(Guid id)
        {
            var restaurant = await _restaurantService.GetByIdAsync(id);
            if (restaurant == null) return NotFound();
            return Ok(restaurant);
        }

        // ==================== RESTAURANT OWNER ENDPOINTS ====================

        /// <summary>
        /// POST /api/restaurants - Register new restaurant.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Buyer,Restaurant,Admin")]
        [SwaggerOperation(Summary = "Create restaurant", Description = "Register new restaurant")]
        [SwaggerResponse(201, "Restaurant created", typeof(RestaurantDto))]
        public async Task<ActionResult<RestaurantDto>> Create([FromBody] CreateRestaurantRequest request)
        {
            var ownerId = GetCurrentUserId();
            var restaurant = await _restaurantService.CreateAsync(request, ownerId);
            return CreatedAtAction(nameof(Get), new { id = restaurant.Id }, restaurant);
        }

        /// <summary>
        /// PUT /api/restaurants/{id} - Update restaurant.
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Update restaurant", Description = "Update restaurant information")]
        public async Task<ActionResult<RestaurantDto>> Update(Guid id, [FromBody] UpdateRestaurantRequest request)
        {
            var restaurant = await _restaurantService.UpdateAsync(id, request);
            return Ok(restaurant);
        }

        /// <summary>
        /// DELETE /api/restaurants/{id} - Delete restaurant.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Delete restaurant", Description = "Soft delete restaurant")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _restaurantService.SoftDeleteAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "Restaurant deleted successfully" });
        }

        /// <summary>
        /// POST /api/restaurants/{id}/verify-docs - Submit verification documents.
        /// </summary>
        [HttpPost("{id:guid}/verify-docs")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Submit documents", Description = "Submit verification documents")]
        public async Task<IActionResult> SubmitDocs(Guid id, [FromBody] VerificationDocumentsRequest request)
        {
            var success = await _restaurantService.SubmitVerificationDocumentsAsync(id, request);
            if (!success) return NotFound();
            return Ok(new { message = "Documents submitted successfully" });
        }

        /// <summary>
        /// GET /api/restaurants/{id}/stats - Get restaurant statistics.
        /// </summary>
        [HttpGet("{id:guid}/stats")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Get stats", Description = "Get restaurant sales statistics")]
        public async Task<ActionResult<RestaurantStatsDto>> GetStats(Guid id)
        {
            var stats = await _restaurantService.GetStatsAsync(id);
            return Ok(stats);
        }

        // ==================== ADMIN/AUDITOR ENDPOINTS ====================

        /// <summary>
        /// GET /api/restaurants/pending - List pending verification.
        /// </summary>
        [HttpGet("pending")]
        [Authorize(Roles = "Auditor,Admin")]
        [SwaggerOperation(Summary = "Pending verification", Description = "Get restaurants pending verification")]
        public async Task<ActionResult<PagedResult<RestaurantDto>>> Pending([FromQuery] PaginationRequest pagination)
        {
            var restaurants = await _restaurantService.GetPendingVerificationAsync(pagination);
            return Ok(restaurants);
        }

        /// <summary>
        /// POST /api/restaurants/{id}/approve - Approve restaurant.
        /// </summary>
        [HttpPost("{id:guid}/approve")]
        [Authorize(Roles = "Auditor,Admin")]
        [SwaggerOperation(Summary = "Approve", Description = "Approve restaurant verification")]
        public async Task<IActionResult> Approve(Guid id, [FromBody] ApprovalRequest? request)
        {
            var auditorId = GetCurrentUserId();
            var success = await _restaurantService.VerifyAsync(id, auditorId, request?.Notes);
            if (!success) return NotFound();
            return Ok(new { message = "Restaurant approved successfully" });
        }

        /// <summary>
        /// POST /api/restaurants/{id}/reject - Reject restaurant.
        /// </summary>
        [HttpPost("{id:guid}/reject")]
        [Authorize(Roles = "Auditor,Admin")]
        [SwaggerOperation(Summary = "Reject", Description = "Reject restaurant verification")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] RejectionRequest request)
        {
            var auditorId = GetCurrentUserId();
            var success = await _restaurantService.RejectVerificationAsync(id, auditorId, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Restaurant rejected" });
        }

        /// <summary>
        /// POST /api/restaurants/{id}/revoke - Revoke verification.
        /// </summary>
        [HttpPost("{id:guid}/revoke")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Revoke", Description = "Revoke restaurant verification")]
        public async Task<IActionResult> Revoke(Guid id, [FromBody] RejectionRequest request)
        {
            var adminId = GetCurrentUserId();
            var success = await _restaurantService.RevokeVerificationAsync(id, adminId, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Verification revoked" });
        }

        /// <summary>
        /// PATCH /api/restaurants/{id}/tier - Update premium tier.
        /// </summary>
        [HttpPatch("{id:guid}/tier")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Set tier", Description = "Update premium subscription tier")]
        public async Task<IActionResult> SetTier(Guid id, [FromBody] SetTierRequest request)
        {
            var success = await _restaurantService.UpdatePremiumTierAsync(id, request.Tier, request.ExpiryDate);
            if (!success) return NotFound();
            return Ok(new { message = "Premium tier updated" });
        }

        /// <summary>
        /// PATCH /api/restaurants/{id}/status - Update restaurant status.
        /// </summary>
        [HttpPatch("{id:guid}/status")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Set status", Description = "Update restaurant account status")]
        public async Task<IActionResult> SetStatus(Guid id, [FromBody] SetRestaurantStatusRequest request)
        {
            var success = await _restaurantService.UpdateStatusAsync(id, request.Status, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Status updated" });
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userIdClaim!);
        }
    }

    public class ApprovalRequest
    {
        public string? Notes { get; set; }
    }

    public class RejectionRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class SetTierRequest
    {
        public PremiumTier Tier { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class SetRestaurantStatusRequest
    {
        public AccountStatus Status { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
