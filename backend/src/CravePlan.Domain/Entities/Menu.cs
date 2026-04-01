namespace CravePlan.Domain.Entities;

public sealed class Menu
{
    private readonly List<DishImageAssignment> _dishImageAssignments = [];
    private readonly List<MenuSection> _sections = [];

    private Menu()
    {
    }

    public Menu(Guid restaurantId, string name)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("RestaurantId is required.", nameof(restaurantId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = Guid.NewGuid();
        RestaurantId = restaurantId;
        Name = name;
    }

    public Guid Id { get; private set; }

    public Guid RestaurantId { get; private set; }

    public Restaurant Restaurant { get; private set; } = null!;

    public string Name { get; private set; } = string.Empty;

    public bool PhotosPriority { get; private set; }

    public IReadOnlyList<MenuSection> Sections => _sections;

    public IReadOnlyList<DishImageAssignment> DishImageAssignments => _dishImageAssignments;

    public void Update(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public void SetPhotosPriority(bool value)
    {
        PhotosPriority = value;
    }
}