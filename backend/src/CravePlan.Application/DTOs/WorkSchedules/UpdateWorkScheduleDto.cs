namespace CravePlan.Application.DTOs.WorkSchedules;

public sealed class UpdateWorkScheduleDto
{
    public string? Announcement { get; init; }

    public IReadOnlyList<UpdateScheduleEntryRequest> Entries { get; init; } = [];
}

public sealed class UpdateScheduleEntryRequest
{
    public Guid EntryId { get; init; }

    public bool IsDayOff { get; init; }

    public TimeOnly? OpenTime { get; init; }

    public TimeOnly? CloseTime { get; init; }
}