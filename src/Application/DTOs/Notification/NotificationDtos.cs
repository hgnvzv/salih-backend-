using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// Notification data transfer object.
    /// </summary>
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? RelatedEntityType { get; set; }
        public Guid? RelatedEntityId { get; set; }
        public string? ActionUrl { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public string Channels { get; set; } = string.Empty;
        public bool EmailSent { get; set; }
        public bool SmsSent { get; set; }
        public bool PushSent { get; set; }
        public int Priority { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Send notification request.
    /// </summary>
    public class SendNotificationRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(100)]
        public string Type { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? RelatedEntityType { get; set; }

        public Guid? RelatedEntityId { get; set; }

        [MaxLength(500)]
        public string? ActionUrl { get; set; }

        public string Channels { get; set; } = "InApp"; // InApp, Email, SMS, Push

        public int Priority { get; set; } = 1;
    }
}
