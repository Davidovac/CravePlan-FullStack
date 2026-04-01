using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Restaurants;

public sealed class UpdateCustomTagDto
{
    [Required]
    public Guid TagTypeId { get; init; }

    [Required]
    public string Value { get; init; } = string.Empty;
}
