namespace CravePlan.Domain.Entities;

public sealed class MenuSection
{
    private readonly List<MenuItem> _items = [];

    private MenuSection()
    {
    }

    public MenuSection(Guid menuId, string name, int priorityNumber)
    {
        if (menuId == Guid.Empty)
        {
            throw new ArgumentException("MenuId is required.", nameof(menuId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(priorityNumber, 1);

        Id = Guid.NewGuid();
        MenuId = menuId;
        Name = name;
        PriorityNumber = priorityNumber;
    }

    public Guid Id { get; private set; }

    public Guid MenuId { get; private set; }

    public Menu Menu { get; private set; } = null!;

    public string Name { get; private set; } = string.Empty;

    public int PriorityNumber { get; private set; }

    public IReadOnlyList<MenuItem> Items => _items;

    public void Update(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public void SetPriorityNumber(int value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
        PriorityNumber = value;
    }
}