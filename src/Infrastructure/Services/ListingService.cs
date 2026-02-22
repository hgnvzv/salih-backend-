using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    public class ListingService : IListingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ListingDto?> GetByIdAsync(Guid id)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id, l => l.Restaurant);
            return listing == null ? null : MapToDto(listing);
        }

        public async Task<PagedResult<ListingDto>> GetAllAsync(ListingFilterRequest filter)
        {
            var query = _unitOfWork.Listings.Query().Include(l => l.Restaurant);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return new PagedResult<ListingDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<ListingDto>> GetActiveAsync(ListingFilterRequest filter)
        {
            var query = _unitOfWork.Listings.Query()
                .Include(l => l.Restaurant)
                .Where(l => l.Status == ListingStatus.Active && !l.IsDeleted);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return new PagedResult<ListingDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<ListingDto>> GetByRestaurantAsync(Guid restaurantId, ListingFilterRequest filter)
        {
            var query = _unitOfWork.Listings.Query()
                .Include(l => l.Restaurant)
                .Where(l => l.RestaurantId == restaurantId);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return new PagedResult<ListingDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<ListingDto>> GetPendingModerationAsync(PaginationRequest pagination)
        {
            var query = _unitOfWork.Listings.Query()
                .Include(l => l.Restaurant)
                .Where(l => l.Status == ListingStatus.Pending);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return new PagedResult<ListingDto> { Items = items, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<ListingDto>> SearchAsync(SearchListingsRequest request)
        {
            var query = _unitOfWork.Listings.Query()
                .Include(l => l.Restaurant)
                .Where(l => l.Status == ListingStatus.Active);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(l => MapToDto(l))
                .ToListAsync();

            return new PagedResult<ListingDto> { Items = items, PageNumber = request.PageNumber, PageSize = request.PageSize, TotalCount = totalCount };
        }

        public async Task<ListingDto> CreateAsync(CreateListingRequest request, Guid restaurantId)
        {
            var listing = new Listing
            {
                Title = request.Title,
                Description = request.Description,
                Type = request.Type,
                OriginalPrice = request.OriginalPrice,
                CurrentPrice = request.OriginalPrice,
                QuantityAvailable = request.QuantityAvailable,
                Unit = request.Unit,
                PreparedAt = request.PreparedAt,
                ExpiresAt = request.ExpiresAt,
                PickupStartTime = request.PickupStartTime,
                PickupEndTime = request.PickupEndTime,
                IsPickupAvailable = request.IsPickupAvailable,
                IsDeliveryAvailable = request.IsDeliveryAvailable,
                DeliveryFee = request.DeliveryFee,
                MaxDeliveryDistanceKm = request.MaxDeliveryDistanceKm,
                DietaryInfo = request.DietaryInfo,
                Allergens = request.Allergens,
                StorageInstructions = request.StorageInstructions,
                Ingredients = request.Ingredients,
                Brand = request.Brand,
                Condition = request.Condition,
                ImageUrls = request.ImageUrls != null ? string.Join(",", request.ImageUrls) : null,
                PrimaryImageUrl = request.PrimaryImageUrl,
                IsDynamicPricingEnabled = request.IsDynamicPricingEnabled,
                MinimumPrice = request.MinimumPrice,
                RestaurantId = restaurantId,
                Status = ListingStatus.Pending
            };

            await _unitOfWork.Listings.AddAsync(listing);
            return MapToDto(listing);
        }

        public async Task<ListingDto> UpdateAsync(Guid id, UpdateListingRequest request)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) throw new InvalidOperationException("Listing not found");

            if (request.Title != null) listing.Title = request.Title;
            if (request.Description != null) listing.Description = request.Description;
            if (request.OriginalPrice.HasValue) { listing.OriginalPrice = request.OriginalPrice.Value; listing.CurrentPrice = request.OriginalPrice.Value; }
            if (request.QuantityAvailable.HasValue) listing.QuantityAvailable = request.QuantityAvailable.Value;
            if (request.Unit != null) listing.Unit = request.Unit;
            if (request.ExpiresAt.HasValue) listing.ExpiresAt = request.ExpiresAt;
            if (request.PickupStartTime.HasValue) listing.PickupStartTime = request.PickupStartTime;
            if (request.PickupEndTime.HasValue) listing.PickupEndTime = request.PickupEndTime;
            if (request.IsPickupAvailable.HasValue) listing.IsPickupAvailable = request.IsPickupAvailable.Value;
            if (request.IsDeliveryAvailable.HasValue) listing.IsDeliveryAvailable = request.IsDeliveryAvailable.Value;
            if (request.DeliveryFee.HasValue) listing.DeliveryFee = request.DeliveryFee;
            if (request.DietaryInfo != null) listing.DietaryInfo = request.DietaryInfo;
            if (request.Allergens != null) listing.Allergens = request.Allergens;
            if (request.StorageInstructions != null) listing.StorageInstructions = request.StorageInstructions;
            if (request.ImageUrls != null) listing.ImageUrls = string.Join(",", request.ImageUrls);
            if (request.PrimaryImageUrl != null) listing.PrimaryImageUrl = request.PrimaryImageUrl;
            if (request.IsDynamicPricingEnabled.HasValue) listing.IsDynamicPricingEnabled = request.IsDynamicPricingEnabled.Value;
            if (request.MinimumPrice.HasValue) listing.MinimumPrice = request.MinimumPrice;

            listing.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Listings.UpdateAsync(listing);
            
            return MapToDto(listing);
        }

        public async Task<bool> ApproveAsync(Guid id, Guid moderatorId, string? notes)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.Status = ListingStatus.Active;
            listing.ModeratedBy = moderatorId;
            listing.ModeratedAt = DateTime.UtcNow;
            listing.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> RejectAsync(Guid id, Guid moderatorId, string reason)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.Status = ListingStatus.Rejected;
            listing.RejectionReason = reason;
            listing.ModeratedBy = moderatorId;
            listing.ModeratedAt = DateTime.UtcNow;
            listing.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> PauseAsync(Guid id, Guid restaurantId)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null || listing.RestaurantId != restaurantId) return false;

            listing.Status = ListingStatus.Paused;
            listing.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> ResumeAsync(Guid id, Guid restaurantId)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null || listing.RestaurantId != restaurantId) return false;

            listing.Status = ListingStatus.Active;
            listing.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> UpdateQuantityAsync(Guid id, decimal newQuantity)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.QuantityAvailable = newQuantity;
            if (newQuantity <= 0)
                listing.Status = ListingStatus.Completed;
            
            listing.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> ApplyDynamicPricingAsync(Guid id)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.ApplyDynamicPricing();
            listing.UpdatedAt = DateTime.UtcNow;
            
            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> UpdateSponsorshipAsync(Guid id, bool isSponsored, DateTime? until, int priority)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.IsSponsored = isSponsored;
            listing.SponsoredUntil = until;
            listing.SponsorshipPriority = priority;
            listing.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> IncrementViewCountAsync(Guid id)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.ViewCount++;
            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(Guid id, Guid deletedBy)
        {
            var listing = await _unitOfWork.Listings.GetByIdAsync(id);
            if (listing == null) return false;

            listing.IsDeleted = true;
            listing.DeletedAt = DateTime.UtcNow;
            listing.Status = ListingStatus.Deleted;

            await _unitOfWork.Listings.UpdateAsync(listing);
            return true;
        }

        private static ListingDto MapToDto(Listing l)
        {
            return new ListingDto
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                Type = l.Type,
                Status = l.Status,
                OriginalPrice = l.OriginalPrice,
                CurrentPrice = l.CurrentPrice,
                DiscountPercentage = l.DiscountPercentage,
                QuantityAvailable = l.QuantityAvailable,
                Unit = l.Unit,
                ExpiresAt = l.ExpiresAt,
                IsPickupAvailable = l.IsPickupAvailable,
                IsDeliveryAvailable = l.IsDeliveryAvailable,
                IsSponsored = l.IsSponsored,
                ViewCount = l.ViewCount,
                OrderCount = l.OrderCount,
                PrimaryImageUrl = l.PrimaryImageUrl,
                RestaurantId = l.RestaurantId,
                RestaurantName = l.Restaurant?.BusinessName ?? "",
                CreatedAt = l.CreatedAt,
                IsVisible = l.IsVisible
            };
        }
    }
}
