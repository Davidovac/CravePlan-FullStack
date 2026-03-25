namespace CravePlan.Domain.Entities;

public sealed class MenuItem
{
    private MenuItem()
    {
    }

    public MenuItem(
        Guid menuSectionId,
        string name,
        string? description,
        decimal price,
        bool isAvailable,
        IEnumerable<string>? images,
        IEnumerable<string>? dietaryFlags,
        IEnumerable<Allergen>? allergens,
        string? sku)
    {
        if (menuSectionId == Guid.Empty)
        {
            throw new ArgumentException("MenuSectionId is required.", nameof(menuSectionId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        Id = Guid.NewGuid();
        MenuSectionId = menuSectionId;
        Name = name;
        Description = description;
        Price = price;
        IsAvailable = isAvailable;
        Images = images?.ToList() ?? [];
        DietaryFlags = dietaryFlags?.ToList() ?? [];
        Allergens = allergens?.ToList() ?? [];
        SKU = sku;
    }

    public Guid Id { get; private set; }

    public Guid MenuSectionId { get; private set; }

    public MenuSection MenuSection { get; private set; } = null!;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public bool IsAvailable { get; private set; }

    public List<string> Images { get; private set; } = [];

    public List<string> DietaryFlags { get; private set; } = [];

    public List<Allergen> Allergens { get; private set; } = [];

    public string? SKU { get; private set; }

    public void Update(
        string name,
        string? description,
        decimal price,
        bool isAvailable,
        IEnumerable<string>? images,
        IEnumerable<string>? dietaryFlags,
        IEnumerable<Allergen>? allergens,
        string? sku)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        Name = name;
        Description = description;
        Price = price;
        IsAvailable = isAvailable;
        Images = images?.ToList() ?? [];
        DietaryFlags = dietaryFlags?.ToList() ?? [];
        Allergens = allergens?.ToList() ?? [];
        SKU = sku;
    }
}