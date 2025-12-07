using Microsoft.EntityFrameworkCore;
using WorkflowManagementSystem.Data;
using WorkflowManagementSystem.Models;

namespace WorkflowManagementSystem.Services;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogActionAsync(int orderId, string userId, AuditAction action, string? description = null, string? oldValue = null, string? newValue = null)
    {
        var auditLog = new AuditLog
        {
            OrderId = orderId,
            UserId = userId,
            Action = action,
            Description = description,
            OldValue = oldValue,
            NewValue = newValue,
            Timestamp = DateTime.UtcNow,
            IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString()
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetAuditLogsForOrderAsync(int orderId)
    {
        return await _context.AuditLogs
            .Include(a => a.User)
            .Where(a => a.OrderId == orderId)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }
}

