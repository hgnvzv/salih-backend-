using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Domain.Entities
{
    /// <summary>
    /// Listing entity for surplus food, raw materials, and kitchen tools.
    /// Business Rule: Listings require approval before becoming visible.
    /// Dynamic Pricing: Prices can auto-reduce as expiry approaches.
    /// </summary>
    public class Listing
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Listing title
        /// </summary>
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description
        /// </summary>
        [MaxLength(5000)]
        public string? Description { get; set; }

        /// <summary>
        /// Type of item being listed
        /// </summary>
        public ListingType Type { get; set; } = ListingType.SurplusFood;

        /// <summary>
        /// Current listing status
        /// </summary>
        public ListingStatus Status { get; set; } = ListingStatus.Pending;

        /// <summary>
        /// Original price before any discounts
        /// </summary>
        [Range(0, 1000000)]
        public decimal OriginalPrice { get; set; }

        /// <summary>
        /// Current selling price (may be reduced dynamically)
        /// </summary>
        [Range(0, 1000000)]
        public decimal CurrentPrice { get; set; }

        /// <summary>
        /// Available quantity
        /// </summary>
        [Range(0, 100000)]
        public decimal QuantityAvailable { get; set; }

        /// <summary>
        /// Unit of measurement (kg, pcs, liters, etc.)
        /// </summary>
        [MaxLength(50)]
        public string Unit { get; set; } = "pcs";

        /// <summary>
        /// For food items: when the food was prepared
        /// </summary>
        public DateTime? PreparedAt { get; set; }

        /// <summary>
        /// Expiration/best-before date
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Pickup start time window
        /// </summary>
        public DateTime? PickupStartTime { get; set; }

        /// <summary>
        /// Pickup end time window
        /// </summary>
        public DateTime? PickupEndTime { get; set; }

        /// <summary>
        /// Whether pickup is available
        /// </summary>
        public bool IsPickupAvailable { get; set; } = true;

        /// <summary>
        /// Whether delivery is available
        /// </summary>
        public bool IsDeliveryAvailable { get; set; } = false;

        /// <summary>
        /// Delivery fee (if applicable)
        /// </summary>
        public decimal? DeliveryFee { get; set; }

        /// <summary>
        /// Maximum delivery distance in km
        /// </summary>
        public double? MaxDeliveryDistanceKm { get; set; }

        /// <summary>
        /// Dietary information (vegetarian, vegan, gluten-free, etc.)
        /// </summary>
        [MaxLength(500)]
        public string? DietaryInfo { get; set; }

        /// <summary>
        /// Allergen warnings
        /// </summary>
        [MaxLength(500)]
        public string? Allergens { get; set; }

        /// <summary>
        /// Storage instructions
        /// </summary>
        [MaxLength(500)]
        public string? StorageInstructions { get; set; }

        /// <summary>
        /// Ingredients list (for prepared food)
        /// </summary>
        [MaxLength(2000)]
        public string? Ingredients { get; set; }

        /// <summary>
        /// Brand/Manufacturer (for tools and raw materials)
        /// </summary>
        [MaxLength(200)]
        public string? Brand { get; set; }

        /// <summary>
        /// Condition (New, Used, Refurbished)
        /// </summary>
        [MaxLength(50)]
        public string? Condition { get; set; }

        /// <summary>
        /// Whether this is a sponsored/promoted listing
        /// </summary>
        public bool IsSponsored { get; set; } = false;

        /// <summary>
        /// Sponsorship expiry date
        /// </summary>
        public DateTime? SponsoredUntil { get; set; }

        /// <summary>
        /// Sponsorship priority score (higher = more prominent placement)
        /// </summary>
        public int SponsorshipPriority { get; set; } = 0;

        /// <summary>
        /// Number of times this listing has been viewed
        /// </summary>
        public int ViewCount { get; set; } = 0;

        /// <summary>
        /// Number of times added to cart
        /// </summary>
        public int CartAddCount { get; set; } = 0;

        /// <summary>
        /// Number of completed orders from this listing
        /// </summary>
        public int OrderCount { get; set; } = 0;

        /// <summary>
        /// Rejection reason if listing was rejected
        /// </summary>
        [MaxLength(1000)]
        public string? RejectionReason { get; set; }

        /// <summary>
        /// ID of moderator who approved/rejected the listing
        /// </summary>
        public Guid? ModeratedBy { get; set; }

        /// <summary>
        /// When listing was moderated
        /// </summary>
        public DateTime? ModeratedAt { get; set; }

        /// <summary>
        /// Foreign key to restaurant
        /// </summary>
        public Guid RestaurantId { get; set; }

        /// <summary>
        /// Navigation property to restaurant
        /// </summary>
        public Restaurant Restaurant { get; set; } = null!;

        /// <summary>
        /// Image URLs (comma-separated or JSON array)
        /// </summary>
        public string? ImageUrls { get; set; }

        /// <summary>
        /// Primary image URL
        /// </summary>
        [MaxLength(500)]
        public string? PrimaryImageUrl { get; set; }

        /// <summary>
        /// Whether dynamic pricing is enabled
        /// </summary>
        public bool IsDynamicPricingEnabled { get; set; } = false;

        /// <summary>
        /// Dynamic pricing rules (JSON)
        /// </summary>
        public string? DynamicPricingRules { get; set; }

        /// <summary>
        /// Minimum price floor for dynamic pricing
        /// </summary>
        public decimal? MinimumPrice { get; set; }

        /// <summary>
        /// When listing was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When listing was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Soft delete flag
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// When listing was deleted
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Check if listing is currently visible to buyers
        /// </summary>
        public bool IsVisible => Status == ListingStatus.Active && 
                                 !IsDeleted && 
                                 QuantityAvailable > 0 &&
                                 (!ExpiresAt.HasValue || ExpiresAt.Value > DateTime.UtcNow);

        /// <summary>
        /// Check if listing is expired
        /// </summary>
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;

        /// <summary>
        /// Calculate discount percentage
        /// </summary>
        public decimal DiscountPercentage => OriginalPrice > 0 
            ? ((OriginalPrice - CurrentPrice) / OriginalPrice) * 100 
            : 0;

        /// <summary>
        /// Check if sponsored status is active
        /// </summary>
        public bool IsSponsorshipActive => IsSponsored && 
                                           SponsoredUntil.HasValue && 
                                           SponsoredUntil.Value > DateTime.UtcNow;

        /// <summary>
        /// Apply dynamic pricing based on time until expiry
        /// </summary>
        public void ApplyDynamicPricing()
        {
            if (!IsDynamicPricingEnabled || !ExpiresAt.HasValue || !MinimumPrice.HasValue)
                return;

            var hoursUntilExpiry = (ExpiresAt.Value - DateTime.UtcNow).TotalHours;
            
            if (hoursUntilExpiry <= 1)
            {
                // Last hour: 70% off
                CurrentPrice = Math.Max(OriginalPrice * 0.30m, MinimumPrice.Value);
            }
            else if (hoursUntilExpiry <= 4)
            {
                // Last 4 hours: 50% off
                CurrentPrice = Math.Max(OriginalPrice * 0.50m, MinimumPrice.Value);
            }
            else if (hoursUntilExpiry <= 12)
            {
                // Last 12 hours: 30% off
                CurrentPrice = Math.Max(OriginalPrice * 0.70m, MinimumPrice.Value);
            }
            else if (hoursUntilExpiry <= 24)
            {
                // Last 24 hours: 20% off
                CurrentPrice = Math.Max(OriginalPrice * 0.80m, MinimumPrice.Value);
            }
        }
    }
}
