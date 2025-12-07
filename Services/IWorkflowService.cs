using WorkflowManagementSystem.Models;

namespace WorkflowManagementSystem.Services;

public interface IWorkflowService
{
    Task<bool> CreateOrderWithApprovalsAsync(Order order, string userId);
    Task<bool> ProcessApprovalAsync(int approvalId, string approverId, ApprovalStatus status, string? comments);
    Task<List<Approval>> GetPendingApprovalsForUserAsync(string userId);
    Task<bool> CanUserApproveAsync(int orderId, string userId);
    Task<int> GetNextStepNumberAsync(int orderId);
    Task<bool> UpdateOrderStatusAsync(int orderId);
}

