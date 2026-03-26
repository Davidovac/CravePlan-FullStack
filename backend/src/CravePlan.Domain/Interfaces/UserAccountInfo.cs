namespace CravePlan.Domain.Interfaces;

public sealed class UserAccountInfo
{
    public string Id { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public bool IsDeactivated { get; init; }

    public IReadOnlyList<string> Roles { get; init; } = [];
}