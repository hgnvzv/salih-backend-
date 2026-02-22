using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Restaurant entity representing sellers on the marketplace.
    /// Business Rule: Restaurants must be verified before listing items.
    /// Monetization: Premium tiers reduce commission rates and unlock features.
    /// </summary>
    public class Restaurant
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Business legal name
        /// </summary>
        [Required, MaxLength(200)]
        public string BusinessName { get; set; } = string.Empty;

        /// <summary>
        /// Business registration number/License ID
        /// </summary>
        [MaxLength(100)]
        public string? BusinessRegistrationNumber { get; set; }

        /// <summary>
        /// Tax identification number
        /// </summary>
        [MaxLength(50)]
        public string? TaxId { get; set; }

        /// <summary>
        /// Restaurant description for profile page
        /// </summary>
        [MaxLength(2000)]
        public string? Description { get; set; }

        /// <summary>
        /// Primary cuisine type (e.g., Italian, Asian, Fast Food)
        /// </summary>
        [MaxLength(100)]
        public string? CuisineType { get; set; }

        /// <summary>
        /// Street address
        /// </summary>
        [Required, MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// City
        /// </summary>
        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// State/Province
        /// </summary>
        [MaxLength(100)]
        public string? State { get; set; }

        /// <summary>
        /// Postal/ZIP code
        /// </summary>
        [MaxLength(20)]
        public string? PostalCode { get; set; }

        /// <summary>
        /// Country code (ISO 3166-1 alpha-2)
        /// </summary>
        [Required, MaxLength(2)]
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// Latitude for geolocation-based search
        /// </summary>
        public double? Latitude { get; set; }

        /// <summary>
        /// Longitude for geolocation-based search
        /// </summary>
        public double? Longitude { get; set; }

        /// <summary>
        /// Primary contact phone
        /// </summary>
        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Business email
        /// </summary>
        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Business website URL
        /// </summary>
        [MaxLength(500)]
        public string? Website { get; set; }

        /// <summary>
        /// Current verification status
        /// </summary>
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

        /// <summary>
        /// When restaurant was verified
        /// </summary>
        public DateTime? VerifiedAt { get; set; }

        /// <summary>
        /// ID of auditor who verified the restaurant
        /// </summary>
        public Guid? VerifiedBy { get; set; }

        /// <summary>
        /// Reason for verification rejection (if applicable)
        /// </summary>
        [MaxLength(1000)]
        public string? VerificationRejectionReason { get; set; }

        /// <summary>
        /// Current premium subscription tier
        /// </summary>
        public PremiumTier PremiumTier { get; set; } = PremiumTier.Free;

        /// <summary>
        /// When premium subscription expires
        /// </summary>
        public DateTime? PremiumExpiresAt { get; set; }

        /// <summary>
        /// Average rating from buyer reviews (1-5)
        /// </summary>
        public decimal AverageRating { get; set; } = 0;

        /// <summary>
        /// Total number of reviews received
        /// </summary>
        public int TotalReviews { get; set; } = 0;

        /// <summary>
        /// Total completed orders
        /// </summary>
        public int TotalOrders { get; set; } = 0;

        /// <summary>
        /// Total sales volume in platform currency
        /// </summary>
        public decimal TotalSalesVolume { get; set; } = 0;

        /// <summary>
        /// Business license document URL
        /// </summary>
        [MaxLength(500)]
        public string? LicenseDocumentUrl { get; set; }

        /// <summary>
        /// Health/safety certificate URL
        /// </summary>
        [MaxLength(500)]
        public string? HealthCertificateUrl { get; set; }

        /// <summary>
        /// Logo image URL
        /// </summary>
        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        /// <summary>
        /// Cover image URL for profile
        /// </summary>
        [MaxLength(500)]
        public string? CoverImageUrl { get; set; }

        /// <summary>
        /// Operating hours in JSON format
        /// </summary>
        public string? OperatingHours { get; set; }

        /// <summary>
        /// Minimum order amount for this restaurant
        /// </summary>
        public decimal? MinimumOrderAmount { get; set; }

        /// <summary>
        /// Account lifecycle status
        /// </summary>
        public AccountStatus Status { get; set; } = AccountStatus.PendingVerification;

        /// <summary>
        /// Timestamp when restaurant profile was created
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
        /// Timestamp when restaurant was deleted (if applicable)
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public ICollection<Order> OrdersAsSeller { get; set; } = new List<Order>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        /// <summary>
        /// Check if restaurant is verified and can list items
        /// </summary>
        public bool CanListItems => VerificationStatus == VerificationStatus.Verified && 
                                    Status == AccountStatus.Active && 
                                    !IsDeleted;

        /// <summary>
        /// Check if restaurant has active premium subscription
        /// </summary>
        public bool HasActivePremium => PremiumTier > PremiumTier.Free && 
                                        PremiumExpiresAt.HasValue && 
                                        PremiumExpiresAt.Value > DateTime.UtcNow;

        /// <summary>
        /// Get effective commission rate based on premium tier
        /// </summary>
        public decimal GetCommissionRate()
        {
            return PremiumTier switch
            {
                PremiumTier.Platinum => 0.05m,  // 5%
                PremiumTier.Gold => 0.08m,       // 8%
                PremiumTier.Silver => 0.12m,     // 12%
                _ => 0.15m                       // 15% for free tier
            };
        }
    }
}
