namespace CravePlan.Application.DTOs.WorkSchedules;

public sealed class WorkScheduleEntryDto
{
    public Guid Id { get; init; }

    public int DayOfWeek { get; init; }

    public string DayName { get; init; } = string.Empty;

    public bool IsDayOff { get; init; }

    public TimeOnly? OpenTime { get; init; }

    public TimeOnly? CloseTime { get; init; }
}