using CravePlan.Application.DTOs.Auth;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CravePlan.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController(IAuthService authService, IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(email) || roles.Count == 0)
        {
            return Unauthorized();
        }

        return Ok(new { userId, email, roles });
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.Success || string.IsNullOrWhiteSpace(result.Token))
        {
            return BadRequest(new { errors = result.Errors ?? ["Unable to create the account."] });
        }

        WriteAuthCookie(result.Token);

        return Ok(new
        {
            result.UserId,
            result.Email,
            result.Roles,
        });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.Success || string.IsNullOrWhiteSpace(result.Token))
        {
            return Unauthorized(new { errors = result.Errors ?? ["Invalid email or password."] });
        }

        WriteAuthCookie(result.Token);

        return Ok(new
        {
            result.UserId,
            result.Email,
            result.Roles,
        });
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("accessToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
        });

        return Ok(new { message = "Logged out successfully." });
    }

    private void WriteAuthCookie(string token)
    {
        var expirationMinutes = _configuration.GetValue("Jwt:ExpirationMinutes", 1440);
        Response.Cookies.Append("accessToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            MaxAge = TimeSpan.FromMinutes(expirationMinutes),
        });
    }
}