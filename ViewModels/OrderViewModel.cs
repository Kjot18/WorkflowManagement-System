using System.ComponentModel.DataAnnotations;
using WorkflowManagementSystem.Models;

namespace WorkflowManagementSystem.ViewModels;

public class OrderViewModel
{
    public int Id { get; set; }
    
    [Required]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Amount")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }
    
    public OrderStatus Status { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<ApprovalViewModel> Approvals { get; set; } = new List<ApprovalViewModel>();
}

public class ApprovalViewModel
{
    public int Id { get; set; }
    public string ApproverName { get; set; } = string.Empty;
    public int StepNumber { get; set; }
    public ApprovalStatus Status { get; set; }
    public string? Comments { get; set; }
    public DateTime? ActionedAt { get; set; }
}

public class CreateOrderViewModel
{
    [Required]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Amount")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }
}

public class ProcessApprovalViewModel
{
    public int ApprovalId { get; set; }
    public int OrderId { get; set; }
    public string OrderTitle { get; set; } = string.Empty;
    public string OrderDescription { get; set; } = string.Empty;
    public decimal OrderAmount { get; set; }
    public int StepNumber { get; set; }
    
    [Display(Name = "Comments")]
    public string? Comments { get; set; }
}

