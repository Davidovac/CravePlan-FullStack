using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests.Entities;

public sealed class DishImageAssignmentTests
{
    [Fact]
    public void Constructor_SetsFields()
    {
        var menuId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();
        var dishImageId = Guid.NewGuid();

        var assignment = new DishImageAssignment(menuId, menuItemId, dishImageId, 4);

        Assert.Equal(menuId, assignment.MenuId);
        Assert.Equal(menuItemId, assignment.MenuItemId);
        Assert.Equal(dishImageId, assignment.DishImageId);
        Assert.Equal(4, assignment.Order);
    }
}