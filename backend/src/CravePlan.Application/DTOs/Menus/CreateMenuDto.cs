using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Menus;

public sealed class CreateMenuDto
{
    [Required]
    public string Name { get; init; } = string.Empty;
}