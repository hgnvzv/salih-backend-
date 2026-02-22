using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// User registration request.
    /// Security: Password is transmitted securely and hashed server-side.
    /// </summary>
    public class RegisterRequest
    {
        [Required, MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required, Phone, MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, MinLength(8), MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        [Required, Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Buyer;
    }

    /// <summary>
    /// User login request.
    /// </summary>
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty; // Email or Phone

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// Authentication response with tokens.
    /// Security: Access token is short-lived, refresh token is long-lived and rotated.
    /// </summary>
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public UserDto User { get; set; } = null!;
    }

    /// <summary>
    /// Password change request.
    /// </summary>
    public class ChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, MinLength(8), MaxLength(100)]
        public string NewPassword { get; set; } = string.Empty;

        [Required, Compare("NewPassword")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    /// <summary>
    /// Profile update request.
    /// </summary>
    public class UpdateProfileRequest
    {
        [MaxLength(200)]
        public string? FullName { get; set; }

        [MaxLength(50)]
        public string? PreferredLanguage { get; set; }

        [MaxLength(50)]
        public string? TimeZone { get; set; }

        [MaxLength(500)]
        public string? ProfileImageUrl { get; set; }
    }
}
