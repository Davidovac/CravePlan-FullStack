using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Admin;

public sealed class UpdateUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Phone]
    public string? PhoneNumber { get; init; }

    [Required]
    public string FirstName { get; init; } = string.Empty;

    [Required]
    public string LastName { get; init; } = string.Empty;
}