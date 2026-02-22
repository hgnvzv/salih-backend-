using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// Restaurant data transfer object.
    /// </summary>
    public class RestaurantDto
    {
        public Guid Id { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string? BusinessRegistrationNumber { get; set; }
        public string? TaxId { get; set; }
        public string? Description { get; set; }
        public string? CuisineType { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string Country { get; set; } = string.Empty;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Website { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public string? VerificationRejectionReason { get; set; }
        public PremiumTier PremiumTier { get; set; }
        public DateTime? PremiumExpiresAt { get; set; }
        public decimal AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSalesVolume { get; set; }
        public string? LogoUrl { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? OperatingHours { get; set; }
        public decimal? MinimumOrderAmount { get; set; }
        public AccountStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanListItems { get; set; }
        public bool HasActivePremium { get; set; }
    }

    /// <summary>
    /// Create restaurant request.
    /// </summary>
    public class CreateRestaurantRequest
    {
        [Required, MaxLength(200)]
        public string BusinessName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? BusinessRegistrationNumber { get; set; }

        [MaxLength(50)]
        public string? TaxId { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? CuisineType { get; set; }

        [Required, MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [Required, MaxLength(2)]
        public string Country { get; set; } = string.Empty;

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Website { get; set; }

        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        [MaxLength(500)]
        public string? CoverImageUrl { get; set; }

        public string? OperatingHours { get; set; }

        public decimal? MinimumOrderAmount { get; set; }
    }

    /// <summary>
    /// Update restaurant request.
    /// </summary>
    public class UpdateRestaurantRequest
    {
        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? CuisineType { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [MaxLength(2)]
        public string? Country { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? Website { get; set; }

        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        [MaxLength(500)]
        public string? CoverImageUrl { get; set; }

        public string? OperatingHours { get; set; }

        public decimal? MinimumOrderAmount { get; set; }
    }

    /// <summary>
    /// Verification documents submission request.
    /// </summary>
    public class VerificationDocumentsRequest
    {
        [Required, MaxLength(500)]
        public string LicenseDocumentUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? HealthCertificateUrl { get; set; }

        [MaxLength(1000)]
        public string? AdditionalNotes { get; set; }
    }

    /// <summary>
    /// Restaurant filter request.
    /// </summary>
    public class RestaurantFilterRequest : PaginationRequest
    {
        public string? SearchTerm { get; set; }
        public VerificationStatus? VerificationStatus { get; set; }
        public PremiumTier? PremiumTier { get; set; }
        public AccountStatus? Status { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? RadiusKm { get; set; }
        public decimal? MinRating { get; set; }
        public string? SortBy { get; set; } // Rating, Distance, Newest, Sales
    }

    /// <summary>
    /// Restaurant statistics DTO.
    /// </summary>
    public class RestaurantStatsDto
    {
        public Guid RestaurantId { get; set; }
        public int TotalListings { get; set; }
        public int ActiveListings { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCommissionPaid { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
    }
}
