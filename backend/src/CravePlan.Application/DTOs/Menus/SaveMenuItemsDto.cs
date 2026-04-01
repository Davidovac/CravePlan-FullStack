using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Menus;

public sealed class SaveMenuItemsDto
{
    [Required]
    public IReadOnlyList<SaveMenuItemRowDto> Items { get; init; } = [];
}