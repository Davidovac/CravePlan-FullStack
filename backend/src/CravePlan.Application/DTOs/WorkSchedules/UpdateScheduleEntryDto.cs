namespace CravePlan.Application.DTOs.WorkSchedules;

public sealed class UpdateScheduleEntryDto
{
    public bool IsDayOff { get; init; }

    public TimeOnly? OpenTime { get; init; }

    public TimeOnly? CloseTime { get; init; }
}