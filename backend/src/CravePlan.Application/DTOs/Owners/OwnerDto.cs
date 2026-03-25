namespace CravePlan.Application.DTOs.Owners;

public sealed class OwnerDto
{
    public Guid Id { get; init; }

    public string UserId { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }
}