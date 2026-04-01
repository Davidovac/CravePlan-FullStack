using System.Reflection;
using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests.Entities;

public sealed class MenuTests
{
    [Fact]
    public void SetPhotosPriority_UpdatesTheFlag()
    {
        var menu = CreateMenu();

        menu.SetPhotosPriority(true);

        Assert.True(menu.PhotosPriority);
    }

    [Fact]
    public void Update_WithWhitespaceName_ThrowsArgumentException()
    {
        var menu = CreateMenu();

        Assert.Throws<ArgumentException>(() => menu.Update("   "));
    }

    [Fact]
    public void DishImageAssignments_StartEmpty()
    {
        var menu = CreateMenu();

        Assert.Empty(menu.DishImageAssignments);
    }

    private static Menu CreateMenu()
    {
        var restaurantId = Guid.NewGuid();
        var menu = new Menu(restaurantId, "Lunch");
        SetPrivateProperty(menu, nameof(Menu.Restaurant), new Restaurant(
            Guid.NewGuid(),
            "Crave Plan",
            "+381601234567",
            "Test restaurant",
            new Address("Street 1", "Belgrade", "11000", "Street 1, Belgrade"),
            null));
        return menu;
    }

    private static void SetPrivateProperty<TTarget, TValue>(TTarget target, string propertyName, TValue value)
    {
        typeof(TTarget)
            .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(target, value);
    }
}