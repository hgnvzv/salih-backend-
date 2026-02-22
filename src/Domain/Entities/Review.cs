using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Review and rating entity for trust and reputation system.
    /// Business Rule: Only verified buyers who completed an order can leave reviews.
    /// Trust: Reviews are moderated and can be reported for abuse.
    /// </summary>
    public class Review
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to order (one review per order)
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Navigation property to order
        /// </summary>
        public Order Order { get; set; } = null!;

        /// <summary>
        /// Foreign key to reviewer (buyer)
        /// </summary>
        public Guid ReviewerId { get; set; }

        /// <summary>
        /// Navigation property to reviewer
        /// </summary>
        public User Reviewer { get; set; } = null!;

        /// <summary>
        /// Foreign key to reviewed restaurant
        /// </summary>
        public Guid RestaurantId { get; set; }

        /// <summary>
        /// Navigation property to restaurant
        /// </summary>
        public Restaurant Restaurant { get; set; } = null!;

        /// <summary>
        /// Rating from 1-5 stars
        /// </summary>
        [Range(1, 5)]
        public int Rating { get; set; }

        /// <summary>
        /// Review title
        /// </summary>
        [MaxLength(200)]
        public string? Title { get; set; }

        /// <summary>
        /// Review comment
        /// </summary>
        [MaxLength(2000)]
        public string? Comment { get; set; }

        /// <summary>
        /// Whether review is visible to public
        /// </summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>
        /// Whether review has been moderated
        /// </summary>
        public bool IsModerated { get; set; } = false;

        /// <summary>
        /// Moderation notes
        /// </summary>
        [MaxLength(1000)]
        public string? ModerationNotes { get; set; }

        /// <summary>
        /// Number of helpful votes
        /// </summary>
        public int HelpfulCount { get; set; } = 0;

        /// <summary>
        /// Number of times reported
        /// </summary>
        public int ReportCount { get; set; } = 0;

        /// <summary>
        /// Response from restaurant owner
        /// </summary>
        [MaxLength(2000)]
        public string? RestaurantResponse { get; set; }

        /// <summary>
        /// When restaurant responded
        /// </summary>
        public DateTime? RestaurantRespondedAt { get; set; }

        /// <summary>
        /// When review was submitted
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When review was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Soft delete flag
        /// </summary>
        public bool IsDeleted { get; set; } = false;
    }
}
