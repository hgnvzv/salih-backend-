using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Service interface for audit logging.
    /// Business Context: Compliance, security monitoring, and forensic analysis.
    /// </summary>
    public interface IAuditService
    {
        Task LogAsync(AuditAction action, string description, Guid? userId = null, 
                      string? entityType = null, Guid? entityId = null,
                      string? oldValues = null, string? newValues = null,
                      bool success = true, string? errorMessage = null);
        
        Task<PagedResult<AuditLogDto>> GetAllAsync(AuditFilterRequest filter);
        Task<PagedResult<AuditLogDto>> GetByUserAsync(Guid userId, PaginationRequest pagination);
        Task<PagedResult<AuditLogDto>> GetByEntityAsync(string entityType, Guid entityId);
        Task<PagedResult<AuditLogDto>> GetByActionAsync(AuditAction action, PaginationRequest pagination);
        Task<AuditStatsDto> GetStatsAsync(DateTime startDate, DateTime endDate);
    }
}
