using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Abuse report entity for trust and safety.
    /// Business Rule: Users can report listings, reviews, or other users for violations.
    /// </summary>
    public class Report
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Foreign key to reporting user
        /// </summary>
        public Guid ReporterId { get; set; }

        /// <summary>
        /// Navigation property to reporter
        /// </summary>
        public User Reporter { get; set; } = null!;

        /// <summary>
        /// Type of entity being reported: Listing, Review, User, Order
        /// </summary>
        [Required, MaxLength(50)]
        public string ReportedEntityType { get; set; } = string.Empty;

        /// <summary>
        /// ID of entity being reported
        /// </summary>
        public Guid ReportedEntityId { get; set; }

        /// <summary>
        /// Category of violation
        /// </summary>
        [Required, MaxLength(100)]
        public string Category { get; set; } = string.Empty;
        // Categories: Fraud, Misrepresentation, FoodSafety, Harassment, Spam, Other

        /// <summary>
        /// Detailed description of the issue
        /// </summary>
        [Required, MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Evidence URLs (JSON array)
        /// </summary>
        public string? EvidenceUrls { get; set; }

        /// <summary>
        /// Current status of the report
        /// </summary>
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, UnderReview, Resolved, Rejected

        /// <summary>
        /// Resolution outcome
        /// </summary>
        [MaxLength(50)]
        public string? Resolution { get; set; } // ActionTaken, NoViolation, InsufficientEvidence

        /// <summary>
        /// Resolution notes
        /// </summary>
        [MaxLength(2000)]
        public string? ResolutionNotes { get; set; }

        /// <summary>
        /// ID of admin who resolved the report
        /// </summary>
        public Guid? ResolvedBy { get; set; }

        /// <summary>
        /// When report was resolved
        /// </summary>
        public DateTime? ResolvedAt { get; set; }

        /// <summary>
        /// Priority level (1-5, higher = more urgent)
        /// </summary>
        public int Priority { get; set; } = 1;

        /// <summary>
        /// Whether reporter should be notified of resolution
        /// </summary>
        public bool NotifyReporter { get; set; } = true;

        /// <summary>
        /// When report was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When report was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
