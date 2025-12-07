using WorkflowManagementSystem.Models;

namespace WorkflowManagementSystem.Services;

public interface IAuditService
{
    Task LogActionAsync(int orderId, string userId, AuditAction action, string? description = null, string? oldValue = null, string? newValue = null);
    Task<List<AuditLog>> GetAuditLogsForOrderAsync(int orderId);
}

