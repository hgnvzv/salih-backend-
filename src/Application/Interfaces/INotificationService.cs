using RestaurantWasteSolution.Application.DTOs;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for notification management.
    /// Business Context: Multi-channel communication with users.
    /// </summary>
    public interface INotificationService
    {
        Task<NotificationDto> SendAsync(SendNotificationRequest request);
        Task SendToUserAsync(Guid userId, string type, string title, string message, 
                             string? entityType = null, Guid? entityId = null);
        Task SendToRestaurantAsync(Guid restaurantId, string type, string title, string message,
                                   string? entityType = null, Guid? entityId = null);
        Task SendToAdminsAsync(string type, string title, string message,
                               string? entityType = null, Guid? entityId = null);
        Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(Guid userId, PaginationRequest pagination);
        Task<bool> MarkAsReadAsync(Guid notificationId, Guid userId);
        Task<bool> MarkAllAsReadAsync(Guid userId);
        Task<int> GetUnreadCountAsync(Guid userId);
        Task<bool> DeleteAsync(Guid notificationId, Guid userId);
    }
}
