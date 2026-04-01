namespace CravePlan.Application.DTOs.Menus;

public sealed class MenuItemDto
{
    public Guid Id { get; init; }

    public Guid MenuSectionId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public decimal Price { get; init; }

    public bool IsAvailable { get; init; }

    public IReadOnlyList<string> Images { get; init; } = [];

    public IReadOnlyList<string> DietaryFlags { get; init; } = [];

    public IReadOnlyList<AllergenDto> Allergens { get; init; } = [];

    public string? Sku { get; init; }
}

public sealed class AllergenDto
{
    public string Name { get; init; } = string.Empty;

    public string Ingredient { get; init; } = string.Empty;
}