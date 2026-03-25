namespace CravePlan.Domain.Entities;

public sealed class Owner
{
    private Owner()
    {
    }

    public Owner(string userId)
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