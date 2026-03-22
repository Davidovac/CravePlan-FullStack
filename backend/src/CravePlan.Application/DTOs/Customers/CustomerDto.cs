namespace CravePlan.Application.DTOs.Customers;

public sealed class CustomerDto
{
    public Guid Id { get; init; }

    public string UserId { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }
}