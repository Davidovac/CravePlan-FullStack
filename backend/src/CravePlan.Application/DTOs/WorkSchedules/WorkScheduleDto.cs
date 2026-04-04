namespace CravePlan.Application.DTOs.WorkSchedules;

public sealed class WorkScheduleDto
{
    public Guid Id { get; init; }

    public Guid RestaurantId { get; init; }

    public string? Announcement { get; init; }

    public IReadOnlyList<WorkScheduleEntryDto> Entries { get; init; } = [];
}