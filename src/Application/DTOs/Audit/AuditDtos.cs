using RestaurantWasteSolution.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RestaurantWasteSolution.Application.DTOs
{
    /// <summary>
    /// Audit log data transfer object.
    /// </summary>
    public class AuditLogDto
    {
        public Guid Id { get; set; }
        public AuditAction Action { get; set; }
        public string ActionName { get; set; } = string.Empty;
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public string? EntityType { get; set; }
        public Guid? EntityId { get; set; }
        public string? Description { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? IpAddress { get; set; }
        public string? RequestPath { get; set; }
        public string? HttpMethod { get; set; }
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public long? ExecutionTimeMs { get; set; }
        public DateTime Timestamp { get; set; }
    }

    /// <summary>
    /// Audit filter request.
    /// </summary>
    public class AuditFilterRequest : PaginationRequest
    {
        public AuditAction? Action { get; set; }
        public Guid? UserId { get; set; }
        public string? EntityType { get; set; }
        public Guid? EntityId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool? Success { get; set; }
    }

    /// <summary>
    /// Audit statistics DTO.
    /// </summary>
    public class AuditStatsDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalActions { get; set; }
        public int SuccessfulActions { get; set; }
        public int FailedActions { get; set; }
        public List<ActionsByTypeDto> ActionsByType { get; set; } = new();
        public List<ActionsByUserDto> TopUsers { get; set; } = new();
        public double AverageExecutionTimeMs { get; set; }
    }

    public class ActionsByTypeDto
    {
        public AuditAction Action { get; set; }
        public string ActionName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ActionsByUserDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int ActionCount { get; set; }
    }
}
