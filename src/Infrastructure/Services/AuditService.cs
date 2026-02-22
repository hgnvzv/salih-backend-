using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Application.DTOs;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Infrastructure.Services
{
    /// <summary>
    /// Audit service for compliance and security logging.
    /// Business Context: Immutable audit trail for all sensitive operations.
    /// </summary>
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogAsync(AuditAction action, string description, Guid? userId = null, 
                                   string? entityType = null, Guid? entityId = null,
                                   string? oldValues = null, string? newValues = null,
                                   bool success = true, string? errorMessage = null)
        {
            var auditLog = new AuditLog
            {
                Action = action,
                Description = description,
                UserId = userId,
                EntityType = entityType,
                EntityId = entityId,
                OldValues = oldValues,
                NewValues = newValues,
                Success = success,
                ErrorMessage = errorMessage,
                Timestamp = DateTime.UtcNow
            };

            await _unitOfWork.AuditLogs.AddAsync(auditLog);
        }

        public async Task<PagedResult<AuditLogDto>> GetAllAsync(AuditFilterRequest filter)
        {
            var query = _unitOfWork.AuditLogs.Query();

            if (filter.Action.HasValue)
                query = query.Where(a => a.Action == filter.Action.Value);

            if (filter.UserId.HasValue)
                query = query.Where(a => a.UserId == filter.UserId.Value);

            if (!string.IsNullOrWhiteSpace(filter.EntityType))
                query = query.Where(a => a.EntityType == filter.EntityType);

            if (filter.EntityId.HasValue)
                query = query.Where(a => a.EntityId == filter.EntityId.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(a => a.Timestamp >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(a => a.Timestamp <= filter.ToDate.Value);

            if (filter.Success.HasValue)
                query = query.Where(a => a.Success == filter.Success.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(a => MapToDto(a))
                .ToListAsync();

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<AuditLogDto>> GetByUserAsync(Guid userId, PaginationRequest pagination)
        {
            var query = _unitOfWork.AuditLogs.Query()
                .Where(a => a.UserId == userId);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(a => MapToDto(a))
                .ToListAsync();

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<AuditLogDto>> GetByEntityAsync(string entityType, Guid entityId)
        {
            var query = _unitOfWork.AuditLogs.Query()
                .Where(a => a.EntityType == entityType && a.EntityId == entityId);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Take(100) // Limit for entity-specific queries
                .Select(a => MapToDto(a))
                .ToListAsync();

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                PageNumber = 1,
                PageSize = items.Count,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<AuditLogDto>> GetByActionAsync(AuditAction action, PaginationRequest pagination)
        {
            var query = _unitOfWork.AuditLogs.Query()
                .Where(a => a.Action == action);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .Select(a => MapToDto(a))
                .ToListAsync();

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<AuditStatsDto> GetStatsAsync(DateTime startDate, DateTime endDate)
        {
            var logs = await _unitOfWork.AuditLogs.GetAllAsync(
                a => a.Timestamp >= startDate && a.Timestamp <= endDate);

            var logList = logs.ToList();

            var actionsByType = logList
                .GroupBy(a => a.Action)
                .Select(g => new ActionsByTypeDto
                {
                    Action = g.Key,
                    ActionName = g.Key.ToString(),
                    Count = g.Count()
                })
                .OrderByDescending(a => a.Count)
                .ToList();

            var topUsers = logList
                .Where(a => a.UserId.HasValue)
                .GroupBy(a => a.UserId!.Value)
                .Select(g => new ActionsByUserDto
                {
                    UserId = g.Key,
                    UserName = g.First().User?.FullName ?? "Unknown",
                    ActionCount = g.Count()
                })
                .OrderByDescending(a => a.ActionCount)
                .Take(10)
                .ToList();

            return new AuditStatsDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalActions = logList.Count,
                SuccessfulActions = logList.Count(a => a.Success),
                FailedActions = logList.Count(a => !a.Success),
                ActionsByType = actionsByType,
                TopUsers = topUsers,
                AverageExecutionTimeMs = logList.Where(a => a.ExecutionTimeMs.HasValue).Average(a => a.ExecutionTimeMs) ?? 0
            };
        }

        private static AuditLogDto MapToDto(AuditLog auditLog)
        {
            return new AuditLogDto
            {
                Id = auditLog.Id,
                Action = auditLog.Action,
                ActionName = auditLog.Action.ToString(),
                UserId = auditLog.UserId,
                UserName = auditLog.User?.FullName,
                UserRole = auditLog.UserRole,
                EntityType = auditLog.EntityType,
                EntityId = auditLog.EntityId,
                Description = auditLog.Description,
                OldValues = auditLog.OldValues,
                NewValues = auditLog.NewValues,
                IpAddress = auditLog.IpAddress,
                RequestPath = auditLog.RequestPath,
                HttpMethod = auditLog.HttpMethod,
                Success = auditLog.Success,
                ErrorMessage = auditLog.ErrorMessage,
                ExecutionTimeMs = auditLog.ExecutionTimeMs,
                Timestamp = auditLog.Timestamp
            };
        }
    }
}
