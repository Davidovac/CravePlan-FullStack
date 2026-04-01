namespace CravePlan.Application.DTOs.Menus;

public sealed class MenuDto
{
    public Guid Id { get; init; }

    public Guid RestaurantId { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool PhotosPriority { get; init; }

    public IReadOnlyList<MenuSectionDto> Sections { get; init; } = [];
}