using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RestaurantWasteSolution.Application.Common;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    /// <summary>
    /// Authentication service implementing JWT-based security.
    /// Business Context: Secure user authentication with refresh token rotation.
    /// Security: BCrypt for passwords, HMAC-SHA256 for JWT signing.
    /// </summary>
    public class AuthService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration, IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _auditService = auditService;
        }

        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, u => u.Restaurant);
            return user == null ? null : MapToDto(user);
        }

        public async Task<UserDto?> GetByEmailAsync(string email)
        {
            var user = await _unitOfWork.Users.GetAllAsync(
                u => u.Email.ToLower() == email.ToLower(),
                u => u.Restaurant);
            return user.FirstOrDefault() == null ? null : MapToDto(user.First());
        }

        public async Task<UserDto?> GetByPhoneAsync(string phoneNumber)
        {
            var user = await _unitOfWork.Users.GetAllAsync(
                u => u.PhoneNumber == phoneNumber,
                u => u.Restaurant);
            return user.FirstOrDefault() == null ? null : MapToDto(user.First());
        }

        public async Task<PagedResult<UserDto>> GetAllAsync(UserFilterRequest filter)
        {
            var query = _unitOfWork.Users.Query();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var search = filter.SearchTerm.ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(search) ||
                                        u.Email.ToLower().Contains(search) ||
                                        u.PhoneNumber.Contains(search));
            }

            if (filter.Role.HasValue)
                query = query.Where(u => u.Role == filter.Role.Value);

            if (filter.Status.HasValue)
                query = query.Where(u => u.Status == filter.Status.Value);

            if (filter.CreatedFrom.HasValue)
                query = query.Where(u => u.CreatedAt >= filter.CreatedFrom.Value);

            if (filter.CreatedTo.HasValue)
                query = query.Where(u => u.CreatedAt <= filter.CreatedTo.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(u => MapToDto(u))
                .ToListAsync();

            return new PagedResult<UserDto>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterRequest request)
        {
            // Check for existing email
            if (await _unitOfWork.Users.ExistsAsync(u => u.Email.ToLower() == request.Email.ToLower()))
                throw new InvalidOperationException(ErrorMessages.EmailAlreadyExists);

            // Check for existing phone
            if (await _unitOfWork.Users.ExistsAsync(u => u.PhoneNumber == request.PhoneNumber))
                throw new InvalidOperationException(ErrorMessages.PhoneAlreadyExists);

            // Admin accounts are auto-activated, others need verification
            var isAdmin = request.Role == UserRole.Admin;
            
            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role,
                Status = isAdmin ? AccountStatus.Active : AccountStatus.PendingVerification,
                EmailVerificationToken = isAdmin ? null : GenerateVerificationToken(),
                PhoneVerificationCode = isAdmin ? null : GeneratePhoneCode(),
                EmailVerifiedAt = isAdmin ? DateTime.UtcNow : null,
                PhoneVerifiedAt = isAdmin ? DateTime.UtcNow : null
            };

            await _unitOfWork.Users.AddAsync(user);
            await _auditService.LogAsync(AuditAction.UserRegistered, 
                $"User registered: {user.Email}", user.Id);

            return MapToDto(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _unitOfWork.Users.GetAllAsync(
                u => u.Email.ToLower() == request.Username.ToLower() || 
                     u.PhoneNumber == request.Username,
                u => u.Restaurant);

            var userEntity = user.FirstOrDefault();

            if (userEntity == null || !BCrypt.Net.BCrypt.Verify(request.Password, userEntity.PasswordHash))
            {
                if (userEntity != null)
                {
                    userEntity.FailedLoginAttempts++;
                    if (userEntity.FailedLoginAttempts >= 5)
                    {
                        userEntity.LockoutUntil = DateTime.UtcNow.AddMinutes(30);
                    }
                    await _unitOfWork.Users.UpdateAsync(userEntity);
                }
                throw new UnauthorizedAccessException(ErrorMessages.InvalidCredentials);
            }

            if (userEntity.IsLockedOut)
                throw new UnauthorizedAccessException(ErrorMessages.AccountSuspended);

            if (!userEntity.CanLogin)
                throw new UnauthorizedAccessException(ErrorMessages.AccountNotActive);

            // Reset failed attempts
            userEntity.FailedLoginAttempts = 0;
            userEntity.LockoutUntil = null;
            userEntity.LastLoginAt = DateTime.UtcNow;

            // Generate tokens
            var accessToken = GenerateAccessToken(userEntity);
            var refreshToken = GenerateRefreshToken();
            userEntity.RefreshToken = refreshToken;
            userEntity.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);

            await _unitOfWork.Users.UpdateAsync(userEntity);
            await _auditService.LogAsync(AuditAction.UserLogin, 
                $"User logged in: {userEntity.Email}", userEntity.Id);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToDto(userEntity)
            };
        }

        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
        {
            var user = await _unitOfWork.Users.GetAllAsync(
                u => u.RefreshToken == refreshToken);

            var userEntity = user.FirstOrDefault();

            if (userEntity == null || 
                userEntity.RefreshTokenExpiresAt == null || 
                userEntity.RefreshTokenExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid or expired refresh token");
            }

            var newAccessToken = GenerateAccessToken(userEntity);
            var newRefreshToken = GenerateRefreshToken();

            userEntity.RefreshToken = newRefreshToken;
            userEntity.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            await _unitOfWork.Users.UpdateAsync(userEntity);

            return new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToDto(userEntity)
            };
        }

        public async Task<bool> VerifyEmailAsync(string token)
        {
            var user = await _unitOfWork.Users.GetAllAsync(
                u => u.EmailVerificationToken == token);

            var userEntity = user.FirstOrDefault();
            if (userEntity == null) return false;

            userEntity.EmailVerifiedAt = DateTime.UtcNow;
            userEntity.EmailVerificationToken = null;
            
            if (userEntity.Status == AccountStatus.PendingVerification)
                userEntity.Status = AccountStatus.Active;

            await _unitOfWork.Users.UpdateAsync(userEntity);
            return true;
        }

        public async Task<bool> VerifyPhoneAsync(string phoneNumber, string code)
        {
            var user = await _unitOfWork.Users.GetAllAsync(
                u => u.PhoneNumber == phoneNumber && u.PhoneVerificationCode == code);

            var userEntity = user.FirstOrDefault();
            if (userEntity == null) return false;

            userEntity.PhoneVerifiedAt = DateTime.UtcNow;
            userEntity.PhoneVerificationCode = null;
            await _unitOfWork.Users.UpdateAsync(userEntity);
            return true;
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                throw new UnauthorizedAccessException("Current password is incorrect");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _unitOfWork.Users.UpdateAsync(user);
            return true;
        }

        public async Task<bool> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            if (!string.IsNullOrWhiteSpace(request.FullName))
                user.FullName = request.FullName;

            if (!string.IsNullOrWhiteSpace(request.PreferredLanguage))
                user.PreferredLanguage = request.PreferredLanguage;

            if (!string.IsNullOrWhiteSpace(request.TimeZone))
                user.TimeZone = request.TimeZone;

            if (!string.IsNullOrWhiteSpace(request.ProfileImageUrl))
                user.ProfileImageUrl = request.ProfileImageUrl;

            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            return true;
        }

        public async Task<bool> UpdateStatusAsync(Guid userId, AccountStatus status, string reason)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.Status = status;
            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);

            await _auditService.LogAsync(AuditAction.UserSuspended, 
                $"User status changed to {status}: {reason}", userId);
            return true;
        }

        public async Task<bool> AssignRoleAsync(Guid userId, UserRole role)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.Role = role;
            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            return true;
        }

        public async Task<bool> LinkToRestaurantAsync(Guid userId, Guid restaurantId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.RestaurantId = restaurantId;
            user.Role = UserRole.Restaurant;
            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            return true;
        }

        public async Task<bool> LogoutAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.RefreshToken = null;
            user.RefreshTokenExpiresAt = null;
            await _unitOfWork.Users.UpdateAsync(user);

            await _auditService.LogAsync(AuditAction.UserLogout, 
                "User logged out", userId);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            user.Status = AccountStatus.Deactivated;
            user.RefreshToken = null;
            await _unitOfWork.Users.UpdateAsync(user);

            await _auditService.LogAsync(AuditAction.UserUpdated, 
                "User account deleted", userId);
            return true;
        }

        private string GenerateAccessToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"]!;
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expiryHours = int.Parse(jwtSettings["ExpiryHours"] ?? "2");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("PhoneNumber", user.PhoneNumber)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expiryHours),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        private string GenerateVerificationToken()
        {
            return Guid.NewGuid().ToString("N");
        }

        private string GeneratePhoneCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                Status = user.Status,
                RestaurantId = user.RestaurantId,
                RestaurantName = user.Restaurant?.BusinessName,
                IsEmailVerified = user.IsEmailVerified,
                IsPhoneVerified = user.IsPhoneVerified,
                PreferredLanguage = user.PreferredLanguage,
                TimeZone = user.TimeZone,
                ProfileImageUrl = user.ProfileImageUrl,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
