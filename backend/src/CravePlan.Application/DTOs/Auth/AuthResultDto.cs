namespace CravePlan.Application.DTOs.Auth;

public sealed class AuthResultDto
{
    public bool Success { get; init; }

    public string? UserId { get; init; }

    public string? Email { get; init; }

    public IReadOnlyList<string>? Roles { get; init; }

    public string? Token { get; init; }

    public IEnumerable<string>? Errors { get; init; }
}