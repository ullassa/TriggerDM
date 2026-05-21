namespace TriggerDM.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using TriggerDM.Core.Interfaces;

[ApiController]
[Route("api/v1/webhooks")]
public class WebhooksController : ControllerBase
{
    private readonly IWebhookService _webhookService;
    private readonly ILogger<WebhooksController> _logger;

    public WebhooksController(IWebhookService webhookService, ILogger<WebhooksController> logger)
    {
        _webhookService = webhookService;
        _logger = logger;
    }

    /// <summary>
    /// Webhook verification endpoint (GET)
    /// </summary>
    [HttpGet("instagram")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> VerifyWebhook(
        [FromQuery] string mode,
        [FromQuery] string challenge,
        [FromQuery(Name = "verify_token")] string verifyToken)
    {
        var (isValid, challengeResponse) = await _webhookService.HandleWebhookChallengeAsync(mode, challenge, verifyToken);

        if (!isValid)
            return Unauthorized();

        return Ok(challengeResponse);
    }

    /// <summary>
    /// Webhook event endpoint (POST)
    /// </summary>
    [HttpPost("instagram")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HandleWebhook()
    {
        try
        {
            var payload = await new StreamReader(Request.Body).ReadToEndAsync();
            var signature = Request.Headers["x-hub-signature-256"].ToString();

            var result = await _webhookService.ProcessCommentWebhookAsync(payload, signature);

            if (!result)
                return BadRequest(new { success = false, message = "Failed to process webhook" });

            return Ok(new { success = true, message = "Webhook processed" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing webhook: {ex.Message}");
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}
