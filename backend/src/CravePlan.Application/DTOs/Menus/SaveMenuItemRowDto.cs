using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Menus;

public sealed class SaveMenuItemRowDto
{
    public Guid? Id { get; init; }

    [Required]
    public string Name { get; init; } = string.Empty;

    public decimal Price { get; init; }
}