using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RestaurantService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RestaurantDto?> GetByIdAsync(Guid id)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            return restaurant == null ? null : MapToDto(restaurant);
        }

        public async Task<RestaurantDto?> GetByUserIdAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user?.RestaurantId == null) return null;
            return await GetByIdAsync(user.RestaurantId.Value);
        }

        public async Task<PagedResult<RestaurantDto>> GetAllAsync(RestaurantFilterRequest filter)
        {
            var query = _unitOfWork.Restaurants.Query();
            
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var search = filter.SearchTerm.ToLower();
                query = query.Where(r => r.BusinessName.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return new PagedResult<RestaurantDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<RestaurantDto>> GetVerifiedAsync(RestaurantFilterRequest filter)
        {
            var query = _unitOfWork.Restaurants.Query()
                .Where(r => r.VerificationStatus == VerificationStatus.Verified && r.Status == AccountStatus.Active);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return new PagedResult<RestaurantDto> { Items = items, PageNumber = filter.PageNumber, PageSize = filter.PageSize, TotalCount = totalCount };
        }

        public async Task<PagedResult<RestaurantDto>> GetPendingVerificationAsync(PaginationRequest pagination)
        {
            var query = _unitOfWork.Restaurants.Query()
                .Where(r => r.VerificationStatus == VerificationStatus.Pending);
            
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return new PagedResult<RestaurantDto> { Items = items, PageNumber = pagination.PageNumber, PageSize = pagination.PageSize, TotalCount = totalCount };
        }

        public async Task<RestaurantDto> CreateAsync(CreateRestaurantRequest request, Guid ownerId)
        {
            var restaurant = new Restaurant
            {
                BusinessName = request.BusinessName,
                BusinessRegistrationNumber = request.BusinessRegistrationNumber,
                TaxId = request.TaxId,
                Description = request.Description,
                CuisineType = request.CuisineType,
                Address = request.Address,
                City = request.City,
                State = request.State,
                PostalCode = request.PostalCode,
                Country = request.Country,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Phone = request.Phone,
                Email = request.Email,
                Website = request.Website,
                LogoUrl = request.LogoUrl,
                CoverImageUrl = request.CoverImageUrl,
                OperatingHours = request.OperatingHours,
                MinimumOrderAmount = request.MinimumOrderAmount,
                VerificationStatus = VerificationStatus.Pending,
                Status = AccountStatus.PendingVerification
            };

            await _unitOfWork.Restaurants.AddAsync(restaurant);
            
            // Link owner to restaurant
            await _unitOfWork.Users.UpdateAsync(new User { Id = ownerId, RestaurantId = restaurant.Id });
            
            return MapToDto(restaurant);
        }

        public async Task<RestaurantDto> UpdateAsync(Guid id, UpdateRestaurantRequest request)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) throw new InvalidOperationException("Restaurant not found");

            if (request.Description != null) restaurant.Description = request.Description;
            if (request.CuisineType != null) restaurant.CuisineType = request.CuisineType;
            if (request.Address != null) restaurant.Address = request.Address;
            if (request.City != null) restaurant.City = request.City;
            if (request.State != null) restaurant.State = request.State;
            if (request.PostalCode != null) restaurant.PostalCode = request.PostalCode;
            if (request.Country != null) restaurant.Country = request.Country;
            if (request.Latitude.HasValue) restaurant.Latitude = request.Latitude;
            if (request.Longitude.HasValue) restaurant.Longitude = request.Longitude;
            if (request.Phone != null) restaurant.Phone = request.Phone;
            if (request.Email != null) restaurant.Email = request.Email;
            if (request.Website != null) restaurant.Website = request.Website;
            if (request.LogoUrl != null) restaurant.LogoUrl = request.LogoUrl;
            if (request.CoverImageUrl != null) restaurant.CoverImageUrl = request.CoverImageUrl;
            if (request.OperatingHours != null) restaurant.OperatingHours = request.OperatingHours;
            if (request.MinimumOrderAmount.HasValue) restaurant.MinimumOrderAmount = request.MinimumOrderAmount;

            restaurant.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            
            return MapToDto(restaurant);
        }

        public async Task<bool> SubmitVerificationDocumentsAsync(Guid id, VerificationDocumentsRequest request)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.LicenseDocumentUrl = request.LicenseDocumentUrl;
            restaurant.HealthCertificateUrl = request.HealthCertificateUrl;
            restaurant.VerificationStatus = VerificationStatus.UnderReview;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> VerifyAsync(Guid id, Guid auditorId, string? notes)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.VerificationStatus = VerificationStatus.Verified;
            restaurant.VerifiedAt = DateTime.UtcNow;
            restaurant.VerifiedBy = auditorId;
            restaurant.Status = AccountStatus.Active;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> RejectVerificationAsync(Guid id, Guid auditorId, string reason)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.VerificationStatus = VerificationStatus.Rejected;
            restaurant.VerificationRejectionReason = reason;
            restaurant.VerifiedBy = auditorId;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> RevokeVerificationAsync(Guid id, Guid adminId, string reason)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.VerificationStatus = VerificationStatus.Revoked;
            restaurant.VerificationRejectionReason = reason;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> UpdatePremiumTierAsync(Guid id, PremiumTier tier, DateTime? expiryDate)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.PremiumTier = tier;
            restaurant.PremiumExpiresAt = expiryDate;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> UpdateStatusAsync(Guid id, AccountStatus status, string reason)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.Status = status;
            restaurant.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> UpdateRatingAsync(Guid id)
        {
            // Calculate average rating from reviews
            var reviews = await _unitOfWork.Reviews.GetAllAsync(r => r.RestaurantId == id);
            var reviewList = reviews.ToList();
            
            if (reviewList.Any())
            {
                var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
                if (restaurant == null) return false;

                restaurant.AverageRating = (decimal)reviewList.Average(r => r.Rating);
                restaurant.TotalReviews = reviewList.Count;
                restaurant.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            }
            return true;
        }

        public async Task<RestaurantStatsDto> GetStatsAsync(Guid id)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync(o => o.SellerId == id);
            var listings = await _unitOfWork.Listings.GetAllAsync(l => l.RestaurantId == id);
            
            var orderList = orders.ToList();
            var listingList = listings.ToList();

            return new RestaurantStatsDto
            {
                RestaurantId = id,
                TotalListings = listingList.Count,
                ActiveListings = listingList.Count(l => l.Status == ListingStatus.Active),
                TotalOrders = orderList.Count,
                CompletedOrders = orderList.Count(o => o.Status == OrderStatus.Completed),
                CancelledOrders = orderList.Count(o => o.Status == OrderStatus.Cancelled),
                TotalRevenue = orderList.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.TotalAmount),
                TotalCommissionPaid = orderList.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.PlatformCommission)
            };
        }

        public async Task<bool> SoftDeleteAsync(Guid id)
        {
            var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
            if (restaurant == null) return false;

            restaurant.IsDeleted = true;
            restaurant.DeletedAt = DateTime.UtcNow;
            restaurant.Status = AccountStatus.Deactivated;

            await _unitOfWork.Restaurants.UpdateAsync(restaurant);
            return true;
        }

        private static RestaurantDto MapToDto(Restaurant r)
        {
            return new RestaurantDto
            {
                Id = r.Id,
                BusinessName = r.BusinessName,
                Description = r.Description,
                VerificationStatus = r.VerificationStatus,
                PremiumTier = r.PremiumTier,
                AverageRating = r.AverageRating,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                CanListItems = r.CanListItems,
                HasActivePremium = r.HasActivePremium
            };
        }
    }
}
