namespace CravePlan.Domain.Entities;

public sealed class DishImageAssignment
{
    private DishImageAssignment()
    {
    }

    public DishImageAssignment(Guid menuId, Guid menuItemId, Guid dishImageId, int order)
    {
        if (menuId == Guid.Empty)
        {
            throw new ArgumentException("MenuId is required.", nameof(menuId));
        }

        if (menuItemId == Guid.Empty)
        {
            throw new ArgumentException("MenuItemId is required.", nameof(menuItemId));
        }

        if (dishImageId == Guid.Empty)
        {
            throw new ArgumentException("DishImageId is required.", nameof(dishImageId));
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);

        Id = Guid.NewGuid();
        MenuId = menuId;
        MenuItemId = menuItemId;
        DishImageId = dishImageId;
        Order = order;
    }

    public Guid Id { get; private set; }

    public Guid MenuId { get; private set; }

    public Menu Menu { get; private set; } = null!;

    public Guid MenuItemId { get; private set; }

    public MenuItem MenuItem { get; private set; } = null!;

    public Guid DishImageId { get; private set; }

    public DishImage DishImage { get; private set; } = null!;

    public int Order { get; private set; }
}