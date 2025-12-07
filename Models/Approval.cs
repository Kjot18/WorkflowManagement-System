using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowManagementSystem.Models;

public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected
}

public class Approval
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int OrderId { get; set; }
    
    [ForeignKey("OrderId")]
    public virtual Order Order { get; set; } = null!;
    
    [Required]
    public string ApproverId { get; set; } = string.Empty;
    
    [ForeignKey("ApproverId")]
    public virtual ApplicationUser Approver { get; set; } = null!;
    
    [Required]
    public int StepNumber { get; set; }
    
    [Required]
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    
    [StringLength(500)]
    public string? Comments { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ActionedAt { get; set; }
}

