using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Notification entity for user alerts and communications.
    /// Business Rule: Multi-channel support (in-app, email, SMS, push).
    /// </summary>
    public class Notification
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to recipient user
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Navigation property to user
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// Notification type/category
        /// </summary>
        [Required, MaxLength(100)]
        public string Type { get; set; } = string.Empty;
        // Types: OrderUpdate, ListingApproved, PaymentReceived, VerificationComplete, etc.

        /// <summary>
        /// Notification title
        /// </summary>
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Notification message body
        /// </summary>
        [Required, MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Related entity type for deep linking
        /// </summary>
        [MaxLength(100)]
        public string? RelatedEntityType { get; set; }

        /// <summary>
        /// Related entity ID for deep linking
        /// </summary>
        public Guid? RelatedEntityId { get; set; }

        /// <summary>
        /// Deep link URL
        /// </summary>
        [MaxLength(500)]
        public string? ActionUrl { get; set; }

        /// <summary>
        /// Whether notification has been read
        /// </summary>
        public bool IsRead { get; set; } = false;

        /// <summary>
        /// When notification was read
        /// </summary>
        public DateTime? ReadAt { get; set; }

        /// <summary>
        /// Delivery channels used
        /// </summary>
        [MaxLength(100)]
        public string Channels { get; set; } = "InApp"; // InApp, Email, SMS, Push (comma-separated)

        /// <summary>
        /// Whether in-app notification was delivered
        /// </summary>
        public bool InAppDelivered { get; set; } = true;

        /// <summary>
        /// Whether email was sent
        /// </summary>
        public bool EmailSent { get; set; } = false;

        /// <summary>
        /// When email was sent
        /// </summary>
        public DateTime? EmailSentAt { get; set; }

        /// <summary>
        /// Whether SMS was sent
        /// </summary>
        public bool SmsSent { get; set; } = false;

        /// <summary>
        /// When SMS was sent
        /// </summary>
        public DateTime? SmsSentAt { get; set; }

        /// <summary>
        /// Whether push notification was sent
        /// </summary>
        public bool PushSent { get; set; } = false;

        /// <summary>
        /// When push was sent
        /// </summary>
        public DateTime? PushSentAt { get; set; }

        /// <summary>
        /// Priority level (1-5)
        /// </summary>
        public int Priority { get; set; } = 1;

        /// <summary>
        /// When notification expires and should be hidden
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// When notification was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
