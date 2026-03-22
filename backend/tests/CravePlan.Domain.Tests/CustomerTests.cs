using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests;

public sealed class CustomerTests
{
    [Fact]
    public void Constructor_WithUserId_SetsUserIdAndTimestamp()
    {
        var before = DateTime.UtcNow;
        var customer = new Customer("user-1");
        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("user-1", customer.UserId);
        Assert.InRange(customer.CreatedAt, before, after);
    }
}