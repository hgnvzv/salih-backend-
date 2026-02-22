using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantWasteSolution.Application.Common;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace RestaurantWasteSolution.API.Controllers
{
    /// <summary>
    /// Listings controller - CRUD for surplus food, materials, and tools.
    /// </summary>
    [ApiController]
    [Route("api/listings")]
    [Produces("application/json")]
    public class ListingsController : ControllerBase
    {
        private readonly IListingService _listingService;
        private readonly IRestaurantService _restaurantService;
        private readonly ILogger<ListingsController> _logger;

        public ListingsController(IListingService listingService, IRestaurantService restaurantService, ILogger<ListingsController> logger)
        {
            _listingService = listingService;
            _restaurantService = restaurantService;
            _logger = logger;
        }

        // ==================== PUBLIC ENDPOINTS ====================

        /// <summary>
        /// GET /api/listings - Browse active listings.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Browse listings", Description = "Get all active listings with filters")]
        public async Task<ActionResult<PagedResult<ListingDto>>> Browse([FromQuery] ListingFilterRequest filter)
        {
            var listings = await _listingService.GetActiveAsync(filter);
            return Ok(listings);
        }

        /// <summary>
        /// GET /api/listings/{id} - Get listing details.
        /// </summary>
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Get listing", Description = "Get listing by ID")]
        public async Task<ActionResult<ListingDto>> Get(Guid id)
        {
            var listing = await _listingService.GetByIdAsync(id);
            if (listing == null) return NotFound();
            
            // Increment view count
            await _listingService.IncrementViewCountAsync(id);
            return Ok(listing);
        }

        /// <summary>
        /// GET /api/listings/search - Search listings.
        /// </summary>
        [HttpGet("search")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Search", Description = "Advanced search with multiple filters")]
        public async Task<ActionResult<PagedResult<ListingDto>>> Search([FromQuery] SearchListingsRequest request)
        {
            var listings = await _listingService.SearchAsync(request);
            return Ok(listings);
        }

        // ==================== SELLER ENDPOINTS ====================

        /// <summary>
        /// GET /api/listings/my - Get my restaurant's listings.
        /// </summary>
        [HttpGet("my")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "My listings", Description = "Get current restaurant's listings")]
        public async Task<ActionResult<PagedResult<ListingDto>>> MyListings([FromQuery] ListingFilterRequest filter)
        {
            var restaurantId = await GetCurrentRestaurantIdAsync();
            var listings = await _listingService.GetByRestaurantAsync(restaurantId, filter);
            return Ok(listings);
        }

        /// <summary>
        /// POST /api/listings - Create new listing.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Create listing", Description = "Create new listing (requires verification)")]
        public async Task<ActionResult<ListingDto>> Create([FromBody] CreateListingRequest request)
        {
            var restaurantId = await GetCurrentRestaurantIdAsync();
            var listing = await _listingService.CreateAsync(request, restaurantId);
            return CreatedAtAction(nameof(Get), new { id = listing.Id }, listing);
        }

        /// <summary>
        /// PUT /api/listings/{id} - Update listing.
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Update listing", Description = "Update listing information")]
        public async Task<ActionResult<ListingDto>> Update(Guid id, [FromBody] UpdateListingRequest request)
        {
            var listing = await _listingService.UpdateAsync(id, request);
            return Ok(listing);
        }

        /// <summary>
        /// DELETE /api/listings/{id} - Delete listing.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Delete listing", Description = "Soft delete listing")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = GetCurrentUserId();
            var success = await _listingService.SoftDeleteAsync(id, userId);
            if (!success) return NotFound();
            return Ok(new { message = "Listing deleted" });
        }

        /// <summary>
        /// POST /api/listings/{id}/pause - Pause listing.
        /// </summary>
        [HttpPost("{id:guid}/pause")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Pause", Description = "Temporarily hide listing")]
        public async Task<IActionResult> Pause(Guid id)
        {
            var restaurantId = await GetCurrentRestaurantIdAsync();
            var success = await _listingService.PauseAsync(id, restaurantId);
            if (!success) return NotFound();
            return Ok(new { message = "Listing paused" });
        }

        /// <summary>
        /// POST /api/listings/{id}/resume - Resume listing.
        /// </summary>
        [HttpPost("{id:guid}/resume")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Resume", Description = "Reactivate paused listing")]
        public async Task<IActionResult> Resume(Guid id)
        {
            var restaurantId = await GetCurrentRestaurantIdAsync();
            var success = await _listingService.ResumeAsync(id, restaurantId);
            if (!success) return NotFound();
            return Ok(new { message = "Listing resumed" });
        }

        /// <summary>
        /// PATCH /api/listings/{id}/qty - Update quantity.
        /// </summary>
        [HttpPatch("{id:guid}/qty")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Update qty", Description = "Update available quantity")]
        public async Task<IActionResult> UpdateQty(Guid id, [FromBody] UpdateQtyRequest request)
        {
            var success = await _listingService.UpdateQuantityAsync(id, request.Quantity);
            if (!success) return NotFound();
            return Ok(new { message = "Quantity updated" });
        }

        /// <summary>
        /// POST /api/listings/{id}/apply-pricing - Apply dynamic pricing.
        /// </summary>
        [HttpPost("{id:guid}/apply-pricing")]
        [Authorize(Roles = "Restaurant,Admin")]
        [SwaggerOperation(Summary = "Apply pricing", Description = "Apply dynamic pricing rules")]
        public async Task<IActionResult> ApplyPricing(Guid id)
        {
            var success = await _listingService.ApplyDynamicPricingAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "Dynamic pricing applied" });
        }

        // ==================== MODERATOR ENDPOINTS ====================

        /// <summary>
        /// GET /api/listings/pending - List pending moderation.
        /// </summary>
        [HttpGet("pending")]
        [Authorize(Roles = "Auditor,Admin")]
        [SwaggerOperation(Summary = "Pending", Description = "Get listings pending moderation")]
        public async Task<ActionResult<PagedResult<ListingDto>>> Pending([FromQuery] PaginationRequest pagination)
        {
            var listings = await _listingService.GetPendingModerationAsync(pagination);
            return Ok(listings);
        }

        /// <summary>
        /// POST /api/listings/{id}/approve - Approve listing.
        /// </summary>
        [HttpPost("{id:guid}/approve")]
        [Authorize(Roles = "Auditor,Admin")]
        [SwaggerOperation(Summary = "Approve", Description = "Approve listing for publication")]
        public async Task<IActionResult> Approve(Guid id, [FromBody] ModeratorNotesRequest? request)
        {
            var moderatorId = GetCurrentUserId();
            var success = await _listingService.ApproveAsync(id, moderatorId, request?.Notes);
            if (!success) return NotFound();
            return Ok(new { message = "Listing approved" });
        }

        /// <summary>
        /// POST /api/listings/{id}/reject - Reject listing.
        /// </summary>
        [HttpPost("{id:guid}/reject")]
        [Authorize(Roles = "Auditor,Admin")]
        [SwaggerOperation(Summary = "Reject", Description = "Reject listing with reason")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] ListingRejectionRequest request)
        {
            var moderatorId = GetCurrentUserId();
            var success = await _listingService.RejectAsync(id, moderatorId, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Listing rejected" });
        }

        // ==================== ADMIN ENDPOINTS ====================

        /// <summary>
        /// PATCH /api/listings/{id}/sponsor - Update sponsorship.
        /// </summary>
        [HttpPatch("{id:guid}/sponsor")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Sponsor", Description = "Set sponsored listing status")]
        public async Task<IActionResult> SetSponsor(Guid id, [FromBody] SponsorRequest request)
        {
            var success = await _listingService.UpdateSponsorshipAsync(id, request.IsSponsored, request.Until, request.Priority);
            if (!success) return NotFound();
            return Ok(new { message = "Sponsorship updated" });
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userIdClaim!);
        }

        private async Task<Guid> GetCurrentRestaurantIdAsync()
        {
            // Check if user is Admin - they can provide restaurantId in request or use first available
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            if (role == "Admin")
            {
                // For Admin, try to get from claim first
                var restaurantIdClaim = User.FindFirst("RestaurantId")?.Value;
                if (restaurantIdClaim != null)
                    return Guid.Parse(restaurantIdClaim);
                
                // If no restaurant linked, get the first available restaurant
                var restaurants = await _restaurantService.GetAllAsync(new RestaurantFilterRequest { PageNumber = 1, PageSize = 1 });
                if (restaurants.Items.Any())
                    return restaurants.Items.First().Id;
            }
            
            // For Restaurant users, get from claim
            var claim = User.FindFirst("RestaurantId")?.Value;
            if (claim == null)
                throw new InvalidOperationException(ErrorMessages.UserNotAssociatedWithRestaurant);
            return Guid.Parse(claim);
        }
    }

    public class UpdateQtyRequest
    {
        public decimal Quantity { get; set; }
    }

    public class ModeratorNotesRequest
    {
        public string? Notes { get; set; }
    }

    public class ListingRejectionRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class SponsorRequest
    {
        public bool IsSponsored { get; set; }
        public DateTime? Until { get; set; }
        public int Priority { get; set; }
    }
}
