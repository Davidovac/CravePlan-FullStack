namespace CravePlan.Application.DTOs.Menus;

public sealed class DishImageAssignmentDto
{
    public Guid Id { get; init; }

    public Guid MenuId { get; init; }

    public Guid MenuItemId { get; init; }

    public string MenuItemName { get; init; } = string.Empty;

    public DishImageDto DishImage { get; init; } = new();

    public int Order { get; init; }
}