using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<NotificationDto> SendAsync(SendNotificationRequest request)
        {
            var notification = new Notification
            {
                UserId = request.UserId,
                Type = request.Type,
                Title = request.Title,
                Message = request.Message,
                RelatedEntityType = request.RelatedEntityType,
                RelatedEntityId = request.RelatedEntityId,
                ActionUrl = request.ActionUrl,
                Channels = request.Channels,
                Priority = request.Priority,
                InAppDelivered = true
            };

            await _unitOfWork.Notifications.AddAsync(notification);
            return MapToDto(notification);
        }

        public async Task SendToUserAsync(Guid userId, string type, string title, string message, 
                                         string? entityType = null, Guid? entityId = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                RelatedEntityType = entityType,
                RelatedEntityId = entityId,
                InAppDelivered = true
            };

            await _unitOfWork.Notifications.AddAsync(notification);
        }

        public async Task SendToRestaurantAsync(Guid restaurantId, string type, string title, string message,
                                                string? entityType = null, Guid? entityId = null)
        {
            // Get all users associated with this restaurant
            var users = await _unitOfWork.Users.GetAllAsync(u => u.RestaurantId == restaurantId);
            
            foreach (var user in users)
            {
                await SendToUserAsync(user.Id, type, title, message, entityType, entityId);
            }
        }

        public async Task SendToAdminsAsync(string type, string title, string message,
                                           string? entityType = null, Guid? entityId = null)
        {
            var admins = await _unitOfWork.Users.GetAllAsync(u => u.Role == Domain.Enums.UserRole.Admin);
            
            foreach (var admin in admins)
            {
                await SendToUserAsync(admin.Id, type, title, message, entityType, entityId);
            }
        }

        public async Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(Guid userId, PaginationRequest pagination)
        {
            var query = _unitOfWork.Notifications.Query()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(n => MapToDto(n))
                .ToListAsync();

            return new PagedResult<NotificationDto> 
            { 
                Items = items, 
                PageNumber = pagination.PageNumber, 
                PageSize = pagination.PageSize, 
                TotalCount = totalCount 
            };
        }

        public async Task<bool> MarkAsReadAsync(Guid notificationId, Guid userId)
        {
            var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
            if (notification == null || notification.UserId != userId) return false;

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await _unitOfWork.Notifications.UpdateAsync(notification);
            return true;
        }

        public async Task<bool> MarkAllAsReadAsync(Guid userId)
        {
            var notifications = await _unitOfWork.Notifications.GetAllAsync(
                n => n.UserId == userId && !n.IsRead);

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _unitOfWork.Notifications.UpdateAsync(notification);
            }

            return true;
        }

        public async Task<int> GetUnreadCountAsync(Guid userId)
        {
            return await _unitOfWork.Notifications.CountAsync(
                n => n.UserId == userId && !n.IsRead);
        }

        public async Task<bool> DeleteAsync(Guid notificationId, Guid userId)
        {
            var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
            if (notification == null || notification.UserId != userId) return false;

            await _unitOfWork.Notifications.DeleteAsync(notification);
            return true;
        }

        private static NotificationDto MapToDto(Notification n)
        {
            return new NotificationDto
            {
                Id = n.Id,
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                RelatedEntityType = n.RelatedEntityType,
                RelatedEntityId = n.RelatedEntityId,
                ActionUrl = n.ActionUrl,
                IsRead = n.IsRead,
                ReadAt = n.ReadAt,
                Channels = n.Channels,
                EmailSent = n.EmailSent,
                SmsSent = n.SmsSent,
                PushSent = n.PushSent,
                Priority = n.Priority,
                CreatedAt = n.CreatedAt
            };
        }
    }
}
