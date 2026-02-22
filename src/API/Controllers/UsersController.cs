using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace RestaurantWasteSolution.API.Controllers
{
    /// <summary>
    /// Users management controller - CRUD operations for user accounts.
    /// </summary>
    [ApiController]
    [Route("api/users")]
    [Produces("application/json")]
    // [Authorize(Roles = "Admin,Auditor")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// GET /api/users - List all users with filters.
        /// </summary>
        [HttpGet]
        [SwaggerOperation(Summary = "List users", Description = "Get all users with pagination and filters")]
        [SwaggerResponse(200, "Users list", typeof(PagedResult<UserDto>))]
        public async Task<ActionResult<PagedResult<UserDto>>> List([FromQuery] UserFilterRequest filter)
        {
            var users = await _userService.GetAllAsync(filter);
            return Ok(users);
        }

        /// <summary>
        /// GET /api/users/{id} - Get user by ID.
        /// </summary>
        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Get user", Description = "Get user details by ID")]
        [SwaggerResponse(200, "User found", typeof(UserDto))]
        [SwaggerResponse(404, "User not found")]
        public async Task<ActionResult<UserDto>> Get(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        /// <summary>
        /// POST /api/users - Create new user.
        /// </summary>
        [HttpPost]
        [SwaggerOperation(Summary = "Create user", Description = "Create new user account")]
        [SwaggerResponse(201, "User created", typeof(UserDto))]
        [SwaggerResponse(400, "Invalid data")]
        [SwaggerResponse(409, "Email/phone already exists")]
        public async Task<ActionResult<UserDto>> Create([FromBody] RegisterRequest request)
        {
            try
            {
                var user = await _userService.RegisterAsync(request);
                return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/users/{id} - Update user profile.
        /// </summary>
        [HttpPut("{id:guid}")]
        [SwaggerOperation(Summary = "Update user", Description = "Update user profile information")]
        [SwaggerResponse(200, "User updated")]
        [SwaggerResponse(404, "User not found")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProfileRequest request)
        {
            var success = await _userService.UpdateProfileAsync(id, request);
            if (!success) return NotFound();
            return Ok(new { message = "User updated successfully" });
        }

        /// <summary>
        /// DELETE /api/users/{id} - Soft delete user.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Delete user", Description = "Soft delete user account")]
        [SwaggerResponse(200, "User deleted")]
        [SwaggerResponse(404, "User not found")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _userService.SoftDeleteAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "User deleted successfully" });
        }

        /// <summary>
        /// PATCH /api/users/{id}/role - Change user role.
        /// </summary>
        [HttpPatch("{id:guid}/role")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Change role", Description = "Change user role (Admin only)")]
        [SwaggerResponse(200, "Role updated")]
        public async Task<IActionResult> SetRole(Guid id, [FromBody] SetRoleRequest request)
        {
            var success = await _userService.AssignRoleAsync(id, request.Role);
            if (!success) return NotFound();
            return Ok(new { message = "Role updated successfully" });
        }

        /// <summary>
        /// PATCH /api/users/{id}/status - Update account status.
        /// </summary>
        [HttpPatch("{id:guid}/status")]
        [SwaggerOperation(Summary = "Update status", Description = "Activate, suspend, or ban user account")]
        [SwaggerResponse(200, "Status updated")]
        public async Task<IActionResult> SetStatus(Guid id, [FromBody] SetStatusRequest request)
        {
            var success = await _userService.UpdateStatusAsync(id, request.Status, request.Reason);
            if (!success) return NotFound();
            return Ok(new { message = "Status updated successfully" });
        }

        /// <summary>
        /// POST /api/users/{id}/link-restaurant - Link user to restaurant.
        /// </summary>
        [HttpPost("{id:guid}/link-restaurant")]
        [SwaggerOperation(Summary = "Link restaurant", Description = "Link user to a restaurant")]
        [SwaggerResponse(200, "Linked successfully")]
        public async Task<IActionResult> LinkRestaurant(Guid id, [FromBody] LinkRestaurantRequest request)
        {
            var success = await _userService.LinkToRestaurantAsync(id, request.RestaurantId);
            if (!success) return NotFound();
            return Ok(new { message = "User linked to restaurant successfully" });
        }
    }

    public class SetRoleRequest
    {
        public UserRole Role { get; set; }
    }

    public class SetStatusRequest
    {
        public AccountStatus Status { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class LinkRestaurantRequest
    {
        public Guid RestaurantId { get; set; }
    }
}
