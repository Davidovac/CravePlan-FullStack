using CravePlan.Application.DTOs.Auth;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[AllowAnonymous]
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

    [HttpPost("register")]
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
            result.Role,
        });
    }

    [HttpPost("login")]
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
            result.Role,
        });
    }

    [HttpPost("logout")]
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