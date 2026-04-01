namespace CravePlan.Application.DTOs.Menus;

public sealed class MenuSectionDto
{
    public Guid Id { get; init; }

    public Guid MenuId { get; init; }

    public string Name { get; init; } = string.Empty;

    public int PriorityNumber { get; init; }

    public IReadOnlyList<MenuItemDto> Items { get; init; } = [];
}