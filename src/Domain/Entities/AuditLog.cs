using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Comprehensive audit log for compliance, security, and debugging.
    /// Business Rule: All sensitive operations must be logged immutably.
    /// Compliance: Required for financial auditing and legal disputes.
    /// </summary>
    public class AuditLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Type of action performed
        /// </summary>
        public AuditAction Action { get; set; }

        /// <summary>
        /// User who performed the action (null for system actions)
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Navigation property to user
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// User's role at time of action
        /// </summary>
        [MaxLength(50)]
        public string? UserRole { get; set; }

        /// <summary>
        /// Entity type affected (e.g., Order, Listing, Restaurant)
        /// </summary>
        [MaxLength(100)]
        public string? EntityType { get; set; }

        /// <summary>
        /// ID of entity affected
        /// </summary>
        public Guid? EntityId { get; set; }

        /// <summary>
        /// Human-readable description of the action
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// Previous values (JSON) for update operations
        /// </summary>
        public string? OldValues { get; set; }

        /// <summary>
        /// New values (JSON) for update operations
        /// </summary>
        public string? NewValues { get; set; }

        /// <summary>
        /// IP address of the user
        /// </summary>
        [MaxLength(50)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// User agent string
        /// </summary>
        [MaxLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Request path/URL
        /// </summary>
        [MaxLength(500)]
        public string? RequestPath { get; set; }

        /// <summary>
        /// HTTP method
        /// </summary>
        [MaxLength(10)]
        public string? HttpMethod { get; set; }

        /// <summary>
        /// Whether the action succeeded
        /// </summary>
        public bool Success { get; set; } = true;

        /// <summary>
        /// Error message if action failed
        /// </summary>
        [MaxLength(2000)]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Execution time in milliseconds
        /// </summary>
        public long? ExecutionTimeMs { get; set; }

        /// <summary>
        /// Timestamp of the action (immutable)
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Additional metadata (JSON)
        /// </summary>
        public string? Metadata { get; set; }
    }
}
