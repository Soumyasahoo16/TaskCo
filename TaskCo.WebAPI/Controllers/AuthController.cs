namespace TaskCo.WebAPI.Controllers;

using Microsoft.AspNetCore.Mvc;
using TaskCo.Application.Common;
using TaskCo.Application.DTOs.Auth;
using TaskCo.Application.Services;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        if (result is null)
            return Conflict(ApiResponse<object?>.Fail("Email already registered.", "CONFLICT"));

        return StatusCode(201, ApiResponse<AuthResponse>.Success(result));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result is null)
            return Unauthorized(ApiResponse<object?>.Fail("Invalid credentials.", "UNAUTHORIZED"));

        return Ok(ApiResponse<AuthResponse>.Success(result));
    }
}
