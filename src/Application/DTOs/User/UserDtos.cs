using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// User data transfer object.
    /// Security: Excludes sensitive fields like password hash and tokens.
    /// </summary>
    public class UserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public AccountStatus Status { get; set; }
        public Guid? RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
        public string PreferredLanguage { get; set; } = string.Empty;
        public string TimeZone { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// User filter request for pagination and search.
    /// </summary>
    public class UserFilterRequest : PaginationRequest
    {
        public string? SearchTerm { get; set; }
        public UserRole? Role { get; set; }
        public AccountStatus? Status { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
    }
}
