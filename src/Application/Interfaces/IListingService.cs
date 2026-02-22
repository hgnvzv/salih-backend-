using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for listing management.
    /// Business Context: Core marketplace functionality with moderation and dynamic pricing.
    /// </summary>
    public interface IListingService
    {
        Task<ListingDto?> GetByIdAsync(Guid id);
        Task<PagedResult<ListingDto>> GetAllAsync(ListingFilterRequest filter);
        Task<PagedResult<ListingDto>> GetActiveAsync(ListingFilterRequest filter);
        Task<PagedResult<ListingDto>> GetByRestaurantAsync(Guid restaurantId, ListingFilterRequest filter);
        Task<PagedResult<ListingDto>> GetPendingModerationAsync(PaginationRequest pagination);
        Task<PagedResult<ListingDto>> SearchAsync(SearchListingsRequest request);
        Task<ListingDto> CreateAsync(CreateListingRequest request, Guid restaurantId);
        Task<ListingDto> UpdateAsync(Guid id, UpdateListingRequest request);
        Task<bool> ApproveAsync(Guid id, Guid moderatorId, string? notes);
        Task<bool> RejectAsync(Guid id, Guid moderatorId, string reason);
        Task<bool> PauseAsync(Guid id, Guid restaurantId);
        Task<bool> ResumeAsync(Guid id, Guid restaurantId);
        Task<bool> UpdateQuantityAsync(Guid id, decimal newQuantity);
        Task<bool> ApplyDynamicPricingAsync(Guid id);
        Task<bool> UpdateSponsorshipAsync(Guid id, bool isSponsored, DateTime? until, int priority);
        Task<bool> IncrementViewCountAsync(Guid id);
        Task<bool> SoftDeleteAsync(Guid id, Guid deletedBy);
    }
}
