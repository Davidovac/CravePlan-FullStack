using CravePlan.Domain.Entities;
using CravePlan.Domain.Enums;

namespace CravePlan.Domain.Tests;

public sealed class TableTests
{
    [Fact]
    public void Constructor_WhenMaxGuestsIsNotPositive_ThrowsArgumentOutOfRangeException()
    {
        var action = () => new Table(
            Guid.NewGuid(),
            0,
            null,
            TablePlacement.Indoor,
            false,
            "0-01",
            null,
            null);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Constructor_WhenMinGuestsExceedsMaxGuests_ThrowsArgumentOutOfRangeException()
    {
        var action = () => new Table(
            Guid.NewGuid(),
            4,
            5,
            TablePlacement.Terrace,
            false,
            "2-01",
            null,
            null);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Constructor_WhenReservableWindowIsInvalid_ThrowsArgumentException()
    {
        var action = () => new Table(
            Guid.NewGuid(),
            4,
            null,
            TablePlacement.Patio,
            true,
            "3-01",
            new TimeOnly(18, 0),
            new TimeOnly(17, 0));

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Update_ChangesMutableFieldsAndKeepsCodeAndId()
    {
        var table = new Table(
            Guid.NewGuid(),
            4,
            null,
            TablePlacement.Indoor,
            false,
            "0-01",
            null,
            null);

        var originalId = table.Id;
        var originalCode = table.Code;

        table.Update(8, 6, TablePlacement.Lounge, true, new TimeOnly(16, 0), new TimeOnly(22, 0));

        Assert.Equal(originalId, table.Id);
        Assert.Equal(originalCode, table.Code);
        Assert.Equal(8, table.MaxGuests);
        Assert.Equal(6, table.MinGuests);
        Assert.Equal(TablePlacement.Lounge, table.PlacedAt);
        Assert.True(table.SmokingArea);
        Assert.Equal(new TimeOnly(16, 0), table.ReservableFrom);
        Assert.Equal(new TimeOnly(22, 0), table.ReservableTo);
    }
}