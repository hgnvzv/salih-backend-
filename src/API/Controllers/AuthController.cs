using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace RestaurantWasteSolution.API.Controllers
{
    /// <summary>
    /// Authentication and user management controller.
    /// Business Context: Entry point for all user authentication flows.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IUserService userService, ILogger<AuthController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Register a new user account.
        /// </summary>
        /// <param name="request">Registration details</param>
        /// <returns>Newly created user with authentication tokens</returns>
        [HttpPost("register")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Register new user", Description = "Creates a new buyer, restaurant, or auditor account")]
        [SwaggerResponse(201, "User registered successfully", typeof(UserDto))]
        [SwaggerResponse(400, "Invalid request data")]
        [SwaggerResponse(409, "Email or phone already registered")]
        public async Task<ActionResult<UserDto>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var user = await _userService.RegisterAsync(request);
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Authenticate user and receive JWT tokens.
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>Access token, refresh token, and user details</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "User login", Description = "Authenticate with email/phone and password")]
        [SwaggerResponse(200, "Login successful", typeof(AuthResponse))]
        [SwaggerResponse(401, "Invalid credentials or account locked")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _userService.LoginAsync(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Refresh access token using refresh token.
        /// </summary>
        /// <param name="request">Refresh token</param>
        /// <returns>New access and refresh tokens</returns>
        [HttpPost("refresh")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Refresh token", Description = "Get new access token using valid refresh token")]
        [SwaggerResponse(200, "Token refreshed", typeof(AuthResponse))]
        [SwaggerResponse(401, "Invalid or expired refresh token")]
        public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var response = await _userService.RefreshTokenAsync(request.RefreshToken);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Logout user and invalidate refresh token.
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        [SwaggerOperation(Summary = "Logout", Description = "Invalidate current refresh token")]
        [SwaggerResponse(200, "Logout successful")]
        public async Task<IActionResult> Logout()
        {
            var userId = GetCurrentUserId();
            await _userService.LogoutAsync(userId);
            return Ok(new { message = "Logged out successfully" });
        }

        /// <summary>
        /// Get current user profile.
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        [SwaggerOperation(Summary = "Get current user", Description = "Retrieve authenticated user profile")]
        [SwaggerResponse(200, "User profile", typeof(UserDto))]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var userId = GetCurrentUserId();
            var user = await _userService.GetByIdAsync(userId);
            
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        /// <summary>
        /// Get user by ID (Admin only).
        /// </summary>
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Auditor")]
        [SwaggerOperation(Summary = "Get user by ID", Description = "Retrieve any user by ID (requires Admin or Auditor role)")]
        [SwaggerResponse(200, "User found", typeof(UserDto))]
        [SwaggerResponse(404, "User not found")]
        public async Task<ActionResult<UserDto>> GetUser(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        /// <summary>
        /// List all users with filtering (Admin only).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "List users", Description = "Get paginated list of all users with filters")]
        [SwaggerResponse(200, "Users list", typeof(PagedResult<UserDto>))]
        public async Task<ActionResult<PagedResult<UserDto>>> GetUsers([FromQuery] UserFilterRequest filter)
        {
            var users = await _userService.GetAllAsync(filter);
            return Ok(users);
        }

        /// <summary>
        /// Update user profile.
        /// </summary>
        [HttpPut("profile")]
        [Authorize]
        [SwaggerOperation(Summary = "Update profile", Description = "Update current user's profile information")]
        [SwaggerResponse(200, "Profile updated")]
        [SwaggerResponse(400, "Invalid data")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var userId = GetCurrentUserId();
            var success = await _userService.UpdateProfileAsync(userId, request);
            
            if (!success)
                return NotFound();

            return Ok(new { message = "Profile updated successfully" });
        }

        /// <summary>
        /// Change password.
        /// </summary>
        [HttpPut("password")]
        [Authorize]
        [SwaggerOperation(Summary = "Change password", Description = "Change current user's password")]
        [SwaggerResponse(200, "Password changed")]
        [SwaggerResponse(400, "Invalid current password")]
        [SwaggerResponse(401, "Unauthorized")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _userService.ChangePasswordAsync(userId, request);
                
                if (!success)
                    return NotFound();

                return Ok(new { message = "Password changed successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Verify email address.
        /// </summary>
        [HttpGet("verify-email")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Verify email", Description = "Verify email address using token sent via email")]
        [SwaggerResponse(200, "Email verified")]
        [SwaggerResponse(400, "Invalid token")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            var success = await _userService.VerifyEmailAsync(token);
            
            if (!success)
                return BadRequest(new { message = "Invalid or expired verification token" });

            return Ok(new { message = "Email verified successfully" });
        }

        /// <summary>
        /// Verify phone number.
        /// </summary>
        [HttpPost("verify-phone")]
        [Authorize]
        [SwaggerOperation(Summary = "Verify phone", Description = "Verify phone number using SMS code")]
        [SwaggerResponse(200, "Phone verified")]
        [SwaggerResponse(400, "Invalid code")]
        public async Task<IActionResult> VerifyPhone([FromBody] VerifyPhoneRequest request)
        {
            var success = await _userService.VerifyPhoneAsync(request.PhoneNumber, request.Code);
            
            if (!success)
                return BadRequest(new { message = "Invalid verification code" });

            return Ok(new { message = "Phone verified successfully" });
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userIdClaim!);
        }
    }

    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class VerifyPhoneRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
