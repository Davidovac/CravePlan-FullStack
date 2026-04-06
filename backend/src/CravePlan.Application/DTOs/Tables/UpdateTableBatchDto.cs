using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Tables;

public sealed class UpdateTableBatchDto
{
    public IReadOnlyList<Guid>? BatchIds { get; init; }

    [Range(1, int.MaxValue)]
    public int TableCount { get; init; }

    public int PlacedAt { get; init; }

    [Range(1, int.MaxValue)]
    public int MaxGuests { get; init; }

    public int? MinGuests { get; init; }

    public bool SmokingArea { get; init; }

    public bool IsRegularTimes { get; init; }

    public TimeOnly? ReservableFrom { get; init; }

    public TimeOnly? ReservableTo { get; init; }
}