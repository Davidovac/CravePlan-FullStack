namespace CravePlan.Application.DTOs.Tables;

public sealed class TableDto
{
    public Guid Id { get; init; }

    public Guid RestaurantId { get; init; }

    public int MaxGuests { get; init; }

    public int? MinGuests { get; init; }

    public int PlacedAt { get; init; }

    public bool SmokingArea { get; init; }

    public string Code { get; init; } = string.Empty;

    public string? ReservableFrom { get; init; }

    public string? ReservableTo { get; init; }
}