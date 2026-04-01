using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Restaurants;

public sealed class RemoveImageDto
{
    [Required]
    public string ImageUrl { get; init; } = string.Empty;
}
