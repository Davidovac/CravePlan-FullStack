namespace CravePlan.Domain.Entities;

public class Customer
{
    private Customer()
    {
    }

    public Customer(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        Id = Guid.NewGuid();
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public string UserId { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }
}