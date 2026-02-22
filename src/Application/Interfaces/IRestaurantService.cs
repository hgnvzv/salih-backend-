using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for restaurant management.
    /// Business Context: Restaurant onboarding, verification, and premium tier management.
    /// </summary>
    public interface IRestaurantService
    {
        Task<RestaurantDto?> GetByIdAsync(Guid id);
        Task<RestaurantDto?> GetByUserIdAsync(Guid userId);
        Task<PagedResult<RestaurantDto>> GetAllAsync(RestaurantFilterRequest filter);
        Task<PagedResult<RestaurantDto>> GetVerifiedAsync(RestaurantFilterRequest filter);
        Task<PagedResult<RestaurantDto>> GetPendingVerificationAsync(PaginationRequest pagination);
        Task<RestaurantDto> CreateAsync(CreateRestaurantRequest request, Guid ownerId);
        Task<RestaurantDto> UpdateAsync(Guid id, UpdateRestaurantRequest request);
        Task<bool> SubmitVerificationDocumentsAsync(Guid id, VerificationDocumentsRequest request);
        Task<bool> VerifyAsync(Guid id, Guid auditorId, string? notes);
        Task<bool> RejectVerificationAsync(Guid id, Guid auditorId, string reason);
        Task<bool> RevokeVerificationAsync(Guid id, Guid adminId, string reason);
        Task<bool> UpdatePremiumTierAsync(Guid id, PremiumTier tier, DateTime? expiryDate);
        Task<bool> UpdateStatusAsync(Guid id, AccountStatus status, string reason);
        Task<bool> UpdateRatingAsync(Guid id);
        Task<RestaurantStatsDto> GetStatsAsync(Guid id);
        Task<bool> SoftDeleteAsync(Guid id);
    }
}
