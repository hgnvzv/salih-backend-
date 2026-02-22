using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// Listing data transfer object.
    /// </summary>
    public class ListingDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ListingType Type { get; set; }
        public ListingStatus Status { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal QuantityAvailable { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime? PreparedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? PickupStartTime { get; set; }
        public DateTime? PickupEndTime { get; set; }
        public bool IsPickupAvailable { get; set; }
        public bool IsDeliveryAvailable { get; set; }
        public decimal? DeliveryFee { get; set; }
        public double? MaxDeliveryDistanceKm { get; set; }
        public string? DietaryInfo { get; set; }
        public string? Allergens { get; set; }
        public string? StorageInstructions { get; set; }
        public string? Ingredients { get; set; }
        public string? Brand { get; set; }
        public string? Condition { get; set; }
        public bool IsSponsored { get; set; }
        public int SponsorshipPriority { get; set; }
        public int ViewCount { get; set; }
        public int OrderCount { get; set; }
        public string? PrimaryImageUrl { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public bool IsDynamicPricingEnabled { get; set; }
        public decimal? MinimumPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExpired { get; set; }

        // Restaurant info
        public Guid RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string RestaurantLogoUrl { get; set; } = string.Empty;
        public decimal RestaurantRating { get; set; }
        public string RestaurantCity { get; set; } = string.Empty;
        public double? DistanceKm { get; set; }
    }

    /// <summary>
    /// Create listing request.
    /// </summary>
    public class CreateListingRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(5000)]
        public string? Description { get; set; }

        public ListingType Type { get; set; } = ListingType.SurplusFood;

        [Required, Range(0.01, 1000000)]
        public decimal OriginalPrice { get; set; }

        [Required, Range(0.01, 100000)]
        public decimal QuantityAvailable { get; set; }

        [MaxLength(50)]
        public string Unit { get; set; } = "pcs";

        public DateTime? PreparedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? PickupStartTime { get; set; }
        public DateTime? PickupEndTime { get; set; }
        public bool IsPickupAvailable { get; set; } = true;
        public bool IsDeliveryAvailable { get; set; } = false;
        public decimal? DeliveryFee { get; set; }
        public double? MaxDeliveryDistanceKm { get; set; }

        [MaxLength(500)]
        public string? DietaryInfo { get; set; }

        [MaxLength(500)]
        public string? Allergens { get; set; }

        [MaxLength(500)]
        public string? StorageInstructions { get; set; }

        [MaxLength(2000)]
        public string? Ingredients { get; set; }

        [MaxLength(200)]
        public string? Brand { get; set; }

        [MaxLength(50)]
        public string? Condition { get; set; }

        public List<string> ImageUrls { get; set; } = new();

        [MaxLength(500)]
        public string? PrimaryImageUrl { get; set; }

        public bool IsDynamicPricingEnabled { get; set; } = false;
        public decimal? MinimumPrice { get; set; }
    }

    /// <summary>
    /// Update listing request.
    /// </summary>
    public class UpdateListingRequest
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        [MaxLength(5000)]
        public string? Description { get; set; }

        [Range(0.01, 1000000)]
        public decimal? OriginalPrice { get; set; }

        [Range(0, 100000)]
        public decimal? QuantityAvailable { get; set; }

        [MaxLength(50)]
        public string? Unit { get; set; }

        public DateTime? ExpiresAt { get; set; }
        public DateTime? PickupStartTime { get; set; }
        public DateTime? PickupEndTime { get; set; }
        public bool? IsPickupAvailable { get; set; }
        public bool? IsDeliveryAvailable { get; set; }
        public decimal? DeliveryFee { get; set; }

        [MaxLength(500)]
        public string? DietaryInfo { get; set; }

        [MaxLength(500)]
        public string? Allergens { get; set; }

        [MaxLength(500)]
        public string? StorageInstructions { get; set; }

        public List<string>? ImageUrls { get; set; }

        [MaxLength(500)]
        public string? PrimaryImageUrl { get; set; }

        public bool? IsDynamicPricingEnabled { get; set; }
        public decimal? MinimumPrice { get; set; }
    }

    /// <summary>
    /// Listing filter request.
    /// </summary>
    public class ListingFilterRequest : PaginationRequest
    {
        public string? SearchTerm { get; set; }
        public ListingType? Type { get; set; }
        public ListingStatus? Status { get; set; }
        public Guid? RestaurantId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? City { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? RadiusKm { get; set; }
        public bool? IsSponsored { get; set; }
        public string? SortBy { get; set; } // PriceAsc, PriceDesc, Newest, ExpiringSoon, Distance
    }

    /// <summary>
    /// Search listings request.
    /// </summary>
    public class SearchListingsRequest : ListingFilterRequest
    {
        public List<ListingType>? Types { get; set; }
        public bool? IsAvailableNow { get; set; }
        public bool? HasDelivery { get; set; }
        public decimal? MinDiscount { get; set; }
        public string? DietaryPreference { get; set; }
    }
}
