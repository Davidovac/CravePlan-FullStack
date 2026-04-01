using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests.Entities;

public sealed class MenuSectionTests
{
    [Fact]
    public void Constructor_SetsPriorityNumber()
    {
        var section = new MenuSection(Guid.NewGuid(), "Main", 2);

        Assert.Equal(2, section.PriorityNumber);
    }

    [Fact]
    public void SetPriorityNumber_WhenValueIsLowerThanOne_ThrowsArgumentOutOfRangeException()
    {
        var section = new MenuSection(Guid.NewGuid(), "Main", 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => section.SetPriorityNumber(0));
    }

    [Fact]
    public void SetPriorityNumber_WhenValueIsValid_UpdatesPriorityNumber()
    {
        var section = new MenuSection(Guid.NewGuid(), "Main", 1);

        section.SetPriorityNumber(3);

        Assert.Equal(3, section.PriorityNumber);
    }
}