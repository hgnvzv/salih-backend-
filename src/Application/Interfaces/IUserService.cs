using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for user management operations.
    /// Business Context: Core user lifecycle management with security and compliance.
    /// </summary>
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(Guid id);
        Task<UserDto?> GetByEmailAsync(string email);
        Task<UserDto?> GetByPhoneAsync(string phoneNumber);
        Task<PagedResult<UserDto>> GetAllAsync(UserFilterRequest filter);
        Task<UserDto> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RefreshTokenAsync(string refreshToken);
        Task<bool> VerifyEmailAsync(string token);
        Task<bool> VerifyPhoneAsync(string phoneNumber, string code);
        Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
        Task<bool> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
        Task<bool> UpdateStatusAsync(Guid userId, AccountStatus status, string reason);
        Task<bool> AssignRoleAsync(Guid userId, UserRole role);
        Task<bool> LinkToRestaurantAsync(Guid userId, Guid restaurantId);
        Task<bool> LogoutAsync(Guid userId);
        Task<bool> SoftDeleteAsync(Guid userId);
    }
}
