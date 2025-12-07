using Microsoft.AspNetCore.Identity;

namespace WorkflowManagementSystem.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Order> CreatedOrders { get; set; } = new List<Order>();
    public virtual ICollection<Approval> Approvals { get; set; } = new List<Approval>();
}

