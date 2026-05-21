namespace TriggerDM.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class AutomationsController : ControllerBase
{
    private readonly IAutomationService _automationService;
    private readonly ILogger<AutomationsController> _logger;

    public AutomationsController(IAutomationService automationService, ILogger<AutomationsController> logger)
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
    /// Create new automation
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AutomationDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateAutomation([FromBody] CreateAutomationRequest request)
    {
        var userId = GetUserId();
        var automation = await _automationService.CreateAsync(userId, request);
        return Created("", new { success = true, data = automation });
    }

    /// <summary>
    /// Get all user automations
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AutomationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutomations()
    {
        var userId = GetUserId();
        var automations = await _automationService.GetUserAutomationsAsync(userId);
        return Ok(new { success = true, data = automations });
    }

    /// <summary>
    /// Get automation by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AutomationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutomation(Guid id)
    {
        var userId = GetUserId();
        var automation = await _automationService.GetByIdAsync(id, userId);
        return Ok(new { success = true, data = automation });
    }

    /// <summary>
    /// Update automation
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AutomationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateAutomation(Guid id, [FromBody] UpdateAutomationRequest request)
    {
        var userId = GetUserId();
        var automation = await _automationService.UpdateAsync(id, userId, request);
        return Ok(new { success = true, data = automation });
    }

    /// <summary>
    /// Toggle automation active status
    /// </summary>
    [HttpPatch("{id}/toggle")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ToggleAutomation(Guid id)
    {
        var userId = GetUserId();
        var isActive = await _automationService.ToggleActiveAsync(id, userId);
        return Ok(new { success = true, message = $"Automation is now {(isActive ? "active" : "inactive")}" });
    }

    /// <summary>
    /// Delete automation
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteAutomation(Guid id)
    {
        var userId = GetUserId();
        var result = await _automationService.DeleteAsync(id, userId);
        
        if (!result)
            return NotFound(new { success = false, message = "Automation not found" });

        return Ok(new { success = true, message = "Automation deleted" });
    }
}
