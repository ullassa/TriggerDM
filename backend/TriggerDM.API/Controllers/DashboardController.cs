namespace TriggerDM.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TriggerDM.Core.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IAutomationService _automationService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IAutomationService automationService, ILogger<DashboardController> logger)
    {
        _automationService = automationService;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : throw new UnauthorizedAccessException();
    }

    /// <summary>
    /// Get dashboard statistics
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboardStats()
    {
        var userId = GetUserId();
        var stats = await _automationService.GetDashboardStatsAsync(userId);
        return Ok(new { success = true, data = stats });
    }
}
