using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Audit trail for order status changes.
    /// Business Rule: Immutable record of every status transition for compliance and dispute resolution.
    /// </summary>
    public class OrderStatusHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to order
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Navigation property to order
        /// </summary>
        public Order Order { get; set; } = null!;

        /// <summary>
        /// Previous status
        /// </summary>
        public OrderStatus FromStatus { get; set; }

        /// <summary>
        /// New status
        /// </summary>
        public OrderStatus ToStatus { get; set; }

        /// <summary>
        /// Reason for status change
        /// </summary>
        [MaxLength(1000)]
        public string? Reason { get; set; }

        /// <summary>
        /// ID of user who made the change (null for system)
        /// </summary>
        public Guid? ChangedBy { get; set; }

        /// <summary>
        /// Name of user who made the change
        /// </summary>
        [MaxLength(200)]
        public string? ChangedByName { get; set; }

        /// <summary>
        /// IP address of the user who made the change
        /// </summary>
        [MaxLength(50)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// When status change occurred
        /// </summary>
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
