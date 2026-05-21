namespace TriggerDM.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class BillingController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<BillingController> _logger;

    public BillingController(IPaymentService paymentService, ILogger<BillingController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : throw new UnauthorizedAccessException();
    }

    /// <summary>
    /// Get all available subscriptions
    /// </summary>
    [HttpGet("subscriptions")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubscriptions()
    {
        var subscriptions = await _paymentService.GetAllSubscriptionsAsync();
        return Ok(new { success = true, data = subscriptions });
    }

    /// <summary>
    /// Initiate payment
    /// </summary>
    [HttpPost("initiate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> InitiatePayment([FromBody] PaymentInitiateRequest request)
    {
        var userId = GetUserId();
        var (orderId, amount, currency) = await _paymentService.InitiatePaymentAsync(userId, request.SubscriptionId);

        return Ok(new
        {
            success = true,
            data = new { orderId, amount, currency }
        });
    }

    /// <summary>
    /// Verify payment
    /// </summary>
    [HttpPost("verify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifyPayment([FromBody] PaymentVerifyRequest request)
    {
        var (success, message) = await _paymentService.VerifyPaymentAsync(
            request.RazorpayOrderId,
            request.RazorpayPaymentId,
            request.RazorpaySignature);

        if (!success)
            return BadRequest(new { success = false, message });

        return Ok(new { success = true, message });
    }
}
