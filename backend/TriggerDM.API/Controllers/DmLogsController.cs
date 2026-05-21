namespace TriggerDM.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DmLogsController : ControllerBase
{
    private readonly IDmLogService _dmLogService;
    private readonly ILogger<DmLogsController> _logger;

    public DmLogsController(IDmLogService dmLogService, ILogger<DmLogsController> logger)
    {
        _dmLogService = dmLogService;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : throw new UnauthorizedAccessException();
    }

    /// <summary>
    /// Get all DM logs for user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DmLogDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDmLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var userId = GetUserId();
        var logs = await _dmLogService.GetLogsAsync(userId, pageNumber, pageSize);
        return Ok(new { success = true, data = logs });
    }

    /// <summary>
    /// Get DM logs for specific automation
    /// </summary>
    [HttpGet("automation/{automationId}")]
    [ProducesResponseType(typeof(IEnumerable<DmLogDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutomationDmLogs(
        Guid automationId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var logs = await _dmLogService.GetAutomationLogsAsync(automationId, pageNumber, pageSize);
        return Ok(new { success = true, data = logs });
    }
}
