using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkflowManagementSystem.Data;
using WorkflowManagementSystem.Models;
using WorkflowManagementSystem.Services;
using WorkflowManagementSystem.ViewModels;

namespace WorkflowManagementSystem.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWorkflowService _workflowService;
    private readonly IAuditService _auditService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        ApplicationDbContext context,
        IWorkflowService workflowService,
        IAuditService auditService,
        UserManager<ApplicationUser> userManager,
        ILogger<OrdersController> logger)
    {
        _context = context;
        _workflowService = workflowService;
        _auditService = auditService;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var user = await _userManager.GetUserAsync(User);
        var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");
        var isManager = await _userManager.IsInRoleAsync(user!, "Manager");

        IQueryable<Order> ordersQuery = _context.Orders.Include(o => o.CreatedBy);

        if (!isAdmin && !isManager)
        {
            ordersQuery = ordersQuery.Where(o => o.CreatedById == userId);
        }

        var orders = await ordersQuery
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var viewModels = orders.Select(o => new OrderViewModel
        {
            Id = o.Id,
            Title = o.Title,
            Description = o.Description,
            Amount = o.Amount,
            Status = o.Status,
            CreatedBy = $"{o.CreatedBy.FirstName} {o.CreatedBy.LastName}",
            CreatedAt = o.CreatedAt
        }).ToList();

        return View(viewModels);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var order = new Order
        {
            Title = model.Title,
            Description = model.Description,
            Amount = model.Amount,
            Status = OrderStatus.Pending,
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow
        };

        var success = await _workflowService.CreateOrderWithApprovalsAsync(order, userId);
        if (success)
        {
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }

        ModelState.AddModelError(string.Empty, "Failed to create order. Please try again.");
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _context.Orders
            .Include(o => o.CreatedBy)
            .Include(o => o.Approvals)
                .ThenInclude(a => a.Approver)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var user = await _userManager.GetUserAsync(User);
        var isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");
        var isManager = await _userManager.IsInRoleAsync(user!, "Manager");

        if (order.CreatedById != userId && !isAdmin && !isManager)
        {
            return Forbid();
        }

        var viewModel = new OrderViewModel
        {
            Id = order.Id,
            Title = order.Title,
            Description = order.Description,
            Amount = order.Amount,
            Status = order.Status,
            CreatedBy = $"{order.CreatedBy.FirstName} {order.CreatedBy.LastName}",
            CreatedAt = order.CreatedAt,
            Approvals = order.Approvals.OrderBy(a => a.StepNumber).Select(a => new ApprovalViewModel
            {
                Id = a.Id,
                ApproverName = $"{a.Approver.FirstName} {a.Approver.LastName}",
                StepNumber = a.StepNumber,
                Status = a.Status,
                Comments = a.Comments,
                ActionedAt = a.ActionedAt
            }).ToList()
        };

        ViewBag.CanApprove = userId != null && await _workflowService.CanUserApproveAsync(id, userId);
        ViewBag.AuditLogs = await _auditService.GetAuditLogsForOrderAsync(id);

        return View(viewModel);
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Approvals()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var pendingApprovals = await _workflowService.GetPendingApprovalsForUserAsync(userId);

        var viewModels = pendingApprovals.Select(a => new ProcessApprovalViewModel
        {
            ApprovalId = a.Id,
            OrderId = a.Order.Id,
            OrderTitle = a.Order.Title,
            OrderDescription = a.Order.Description,
            OrderAmount = a.Order.Amount,
            StepNumber = a.StepNumber
        }).ToList();

        return View(viewModels);
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int approvalId, string? comments)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var success = await _workflowService.ProcessApprovalAsync(approvalId, userId, ApprovalStatus.Approved, comments);
        if (success)
        {
            var approval = await _context.Approvals.Include(a => a.Order).FirstOrDefaultAsync(a => a.Id == approvalId);
            return RedirectToAction(nameof(Details), new { id = approval!.OrderId });
        }

        return RedirectToAction(nameof(Approvals));
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int approvalId, string? comments)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var success = await _workflowService.ProcessApprovalAsync(approvalId, userId, ApprovalStatus.Rejected, comments);
        if (success)
        {
            var approval = await _context.Approvals.Include(a => a.Order).FirstOrDefaultAsync(a => a.Id == approvalId);
            return RedirectToAction(nameof(Details), new { id = approval!.OrderId });
        }

        return RedirectToAction(nameof(Approvals));
    }
}

