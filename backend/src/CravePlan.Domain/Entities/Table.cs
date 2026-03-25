using CravePlan.Domain.Enums;

namespace CravePlan.Domain.Entities;

public sealed class Table
{
    private Table()
    {
    }

    public Table(
        Guid restaurantId,
        int maxGuests,
        int? minGuests,
        TablePlacement placedAt,
        bool smokingArea,
        string code,
        TimeOnly? reservableFrom,
        TimeOnly? reservableTo)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("RestaurantId is required.", nameof(restaurantId));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxGuests);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        if (minGuests.HasValue && (minGuests.Value <= 0 || minGuests.Value > maxGuests))
        {
            throw new ArgumentOutOfRangeException(nameof(minGuests));
        }

        if (reservableFrom.HasValue && reservableTo.HasValue && reservableFrom.Value >= reservableTo.Value)
        {
            throw new ArgumentException("ReservableFrom must be before ReservableTo.");
        }

        Id = Guid.NewGuid();
        RestaurantId = restaurantId;
        MaxGuests = maxGuests;
        MinGuests = minGuests;
        PlacedAt = placedAt;
        SmokingArea = smokingArea;
        Code = code;
        ReservableFrom = reservableFrom;
        ReservableTo = reservableTo;
    }

    public Guid Id { get; private set; }

    public Guid RestaurantId { get; private set; }

    public Restaurant Restaurant { get; private set; } = null!;

    public int MaxGuests { get; private set; }

    public int? MinGuests { get; private set; }

    public TablePlacement PlacedAt { get; private set; }

    public bool SmokingArea { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public TimeOnly? ReservableFrom { get; private set; }

    public TimeOnly? ReservableTo { get; private set; }

    public void Update(int maxGuests, int? minGuests, TablePlacement placedAt, bool smokingArea, TimeOnly? reservableFrom, TimeOnly? reservableTo)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxGuests);

        if (minGuests.HasValue && (minGuests.Value <= 0 || minGuests.Value > maxGuests))
        {
            throw new ArgumentOutOfRangeException(nameof(minGuests));
        }

        if (reservableFrom.HasValue && reservableTo.HasValue && reservableFrom.Value >= reservableTo.Value)
        {
            throw new ArgumentException("ReservableFrom must be before ReservableTo.");
        }

        MaxGuests = maxGuests;
        MinGuests = minGuests;
        PlacedAt = placedAt;
        SmokingArea = smokingArea;
        ReservableFrom = reservableFrom;
        ReservableTo = reservableTo;
    }
}