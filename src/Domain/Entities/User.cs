using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Core user entity representing all user types in the marketplace.
    /// Business Rule: One user can be associated with one restaurant (as owner/manager).
    /// Security: Passwords are hashed with BCrypt, never stored plaintext.
    /// </summary>
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// User's full legal name for contracts and verification
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Unique email address, used for login and notifications
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Unique phone number with country code, used for SMS notifications
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// BCrypt hashed password - never store plaintext
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// User role determining permissions and access levels
        /// </summary>
        public UserRole Role { get; set; } = UserRole.Buyer;

        /// <summary>
        /// Account lifecycle status
        /// </summary>
        public AccountStatus Status { get; set; } = AccountStatus.PendingVerification;

        /// <summary>
        /// Optional: Associated restaurant ID if user is restaurant owner/manager
        /// </summary>
        public Guid? RestaurantId { get; set; }

        /// <summary>
        /// Navigation property to associated restaurant
        /// </summary>
        public Restaurant? Restaurant { get; set; }

        /// <summary>
        /// Email verification token for account activation
        /// </summary>
        public string? EmailVerificationToken { get; set; }

        /// <summary>
        /// When email was verified
        /// </summary>
        public DateTime? EmailVerifiedAt { get; set; }

        /// <summary>
        /// Phone verification code (temporary, should expire)
        /// </summary>
        public string? PhoneVerificationCode { get; set; }

        /// <summary>
        /// When phone was verified
        /// </summary>
        public DateTime? PhoneVerifiedAt { get; set; }

        /// <summary>
        /// JWT refresh token for session management
        /// </summary>
        public string? RefreshToken { get; set; }

        /// <summary>
        /// When refresh token expires
        /// </summary>
        public DateTime? RefreshTokenExpiresAt { get; set; }

        /// <summary>
        /// Number of failed login attempts (security)
        /// </summary>
        public int FailedLoginAttempts { get; set; } = 0;

        /// <summary>
        /// When account will be unlocked after failed attempts
        /// </summary>
        public DateTime? LockoutUntil { get; set; }

        /// <summary>
        /// Last login timestamp for activity tracking
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Last IP address for security monitoring
        /// </summary>
        public string? LastLoginIp { get; set; }

        /// <summary>
        /// User's preferred language for localization
        /// </summary>
        public string PreferredLanguage { get; set; } = "en";

        /// <summary>
        /// User's timezone for displaying dates/times
        /// </summary>
        public string TimeZone { get; set; } = "UTC";

        /// <summary>
        /// Profile image URL
        /// </summary>
        public string? ProfileImageUrl { get; set; }

        /// <summary>
        /// Timestamp when user registered
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp of last profile update
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Soft delete flag
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// Timestamp when user was deleted (if applicable)
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Report> ReportsSubmitted { get; set; } = new List<Report>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

        /// <summary>
        /// Check if user account is currently locked
        /// </summary>
        public bool IsLockedOut => LockoutUntil.HasValue && LockoutUntil.Value > DateTime.UtcNow;

        /// <summary>
        /// Check if user can login (active status and not locked)
        /// </summary>
        public bool CanLogin => Status == AccountStatus.Active && !IsLockedOut && !IsDeleted;

        /// <summary>
        /// Check if email is verified
        /// </summary>
        public bool IsEmailVerified => EmailVerifiedAt.HasValue;

        /// <summary>
        /// Check if phone is verified
        /// </summary>
        public bool IsPhoneVerified => PhoneVerifiedAt.HasValue;
    }
}
