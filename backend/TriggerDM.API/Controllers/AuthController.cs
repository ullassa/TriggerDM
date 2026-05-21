namespace TriggerDM.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] AuthRegisterRequest request)
    {
        var (success, message, data) = await _authService.RegisterAsync(
            request.Email, request.Password, request.FirstName, request.LastName);

        if (!success)
            return BadRequest(new { success = false, message });

        return Created("", new { success = true, message, data });
    }

    /// <summary>
    /// Login user
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] AuthLoginRequest request)
    {
        var (success, message, accessToken, refreshToken, user) = 
            await _authService.LoginAsync(request.Email, request.Password);

        if (!success)
            return Unauthorized(new { success = false, message });

        return Ok(new
        {
            success = true,
            message,
            accessToken,
            refreshToken,
            user
        });
    }

    /// <summary>
    /// Refresh access token
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var (success, message, accessToken) = await _authService.RefreshTokenAsync(request.RefreshToken);

        if (!success)
            return Unauthorized(new { success = false, message });

        return Ok(new { success = true, accessToken });
    }
}
