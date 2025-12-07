using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowManagementSystem.Models;

public enum AuditAction
{
    Created,
    Updated,
    Approved,
    Rejected,
    StatusChanged
}

public class AuditLog
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int OrderId { get; set; }
    
    [ForeignKey("OrderId")]
    public virtual Order Order { get; set; } = null!;
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    [ForeignKey("UserId")]
    public virtual ApplicationUser User { get; set; } = null!;
    
    [Required]
    public AuditAction Action { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? OldValue { get; set; }
    
    [StringLength(500)]
    public string? NewValue { get; set; }
    
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [StringLength(50)]
    public string? IpAddress { get; set; }
}

