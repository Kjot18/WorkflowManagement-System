using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowManagementSystem.Services;

namespace WorkflowManagementSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IWorkflowService _workflowService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IWorkflowService workflowService, ILogger<HomeController> logger)
    {
        _workflowService = workflowService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var pendingApprovals = await _workflowService.GetPendingApprovalsForUserAsync(userId);
        ViewBag.PendingApprovalsCount = pendingApprovals.Count;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}

