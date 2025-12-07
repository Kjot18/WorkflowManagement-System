using Microsoft.EntityFrameworkCore;
using WorkflowManagementSystem.Data;
using WorkflowManagementSystem.Models;

namespace WorkflowManagementSystem.Services;

public class WorkflowService : IWorkflowService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public WorkflowService(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<bool> CreateOrderWithApprovalsAsync(Order order, string userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Save order
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Create approval workflow (2-step: Manager then Admin)
            var managerRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Manager");
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");

            var managers = new List<string>();
            var admins = new List<string>();

            if (managerRole != null)
            {
                managers = await _context.UserRoles
                    .Where(ur => ur.RoleId == managerRole.Id)
                    .Select(ur => ur.UserId)
                    .ToListAsync();
            }

            if (adminRole != null)
            {
                admins = await _context.UserRoles
                    .Where(ur => ur.RoleId == adminRole.Id)
                    .Select(ur => ur.UserId)
                    .ToListAsync();
            }

            // Step 1: Manager approval
            if (managers.Any())
            {
                var managerApproval = new Approval
                {
                    OrderId = order.Id,
                    ApproverId = managers.First(),
                    StepNumber = 1,
                    Status = ApprovalStatus.Pending
                };
                _context.Approvals.Add(managerApproval);
            }

            // Step 2: Admin approval
            if (admins.Any())
            {
                var adminApproval = new Approval
                {
                    OrderId = order.Id,
                    ApproverId = admins.First(),
                    StepNumber = 2,
                    Status = ApprovalStatus.Pending
                };
                _context.Approvals.Add(adminApproval);
            }

            await _context.SaveChangesAsync();

            // Log audit
            await _auditService.LogActionAsync(order.Id, userId, AuditAction.Created, 
                $"Order created: {order.Title}");

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<bool> ProcessApprovalAsync(int approvalId, string approverId, ApprovalStatus status, string? comments)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var approval = await _context.Approvals
                .Include(a => a.Order)
                .FirstOrDefaultAsync(a => a.Id == approvalId);

            if (approval == null || approval.ApproverId != approverId)
                return false;

            if (approval.Status != ApprovalStatus.Pending)
                return false;

            approval.Status = status;
            approval.Comments = comments;
            approval.ActionedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Log audit
            var action = status == ApprovalStatus.Approved ? AuditAction.Approved : AuditAction.Rejected;
            await _auditService.LogActionAsync(approval.OrderId, approverId, action,
                $"Step {approval.StepNumber} {status}: {comments}");

            // If rejected, reject the order
            if (status == ApprovalStatus.Rejected)
            {
                approval.Order.Status = OrderStatus.Rejected;
                approval.Order.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await _auditService.LogActionAsync(approval.OrderId, approverId, AuditAction.StatusChanged,
                    $"Order status changed to Rejected");
            }
            else
            {
                // Check if all approvals are done and update order status
                await UpdateOrderStatusAsync(approval.OrderId);
            }

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<List<Approval>> GetPendingApprovalsForUserAsync(string userId)
    {
        return await _context.Approvals
            .Include(a => a.Order)
            .Include(a => a.Approver)
            .Where(a => a.ApproverId == userId && a.Status == ApprovalStatus.Pending)
            .OrderBy(a => a.StepNumber)
            .ToListAsync();
    }

    public async Task<bool> CanUserApproveAsync(int orderId, string userId)
    {
        var pendingApproval = await _context.Approvals
            .Where(a => a.OrderId == orderId 
                && a.ApproverId == userId 
                && a.Status == ApprovalStatus.Pending)
            .OrderBy(a => a.StepNumber)
            .FirstOrDefaultAsync();

        if (pendingApproval == null)
            return false;

        // Check if previous steps are approved
        var previousSteps = await _context.Approvals
            .Where(a => a.OrderId == orderId && a.StepNumber < pendingApproval.StepNumber)
            .ToListAsync();

        return previousSteps.All(a => a.Status == ApprovalStatus.Approved);
    }

    public async Task<int> GetNextStepNumberAsync(int orderId)
    {
        var maxStep = await _context.Approvals
            .Where(a => a.OrderId == orderId)
            .MaxAsync(a => (int?)a.StepNumber) ?? 0;
        return maxStep + 1;
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
            return false;

        var approvals = await _context.Approvals
            .Where(a => a.OrderId == orderId)
            .ToListAsync();

        if (approvals.All(a => a.Status == ApprovalStatus.Approved))
        {
            order.Status = OrderStatus.Approved;
            order.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await _auditService.LogActionAsync(orderId, "System", AuditAction.StatusChanged,
                $"Order status changed to Approved");
            return true;
        }
        else if (approvals.Any(a => a.Status == ApprovalStatus.Pending))
        {
            order.Status = OrderStatus.InReview;
            order.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return true;
    }
}

