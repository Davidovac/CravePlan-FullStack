using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Auth;

public sealed class RegisterRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    [Required]
    public string ConfirmPassword { get; init; } = string.Empty;
}