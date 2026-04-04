namespace CravePlan.Domain.Entities;

public sealed class WorkScheduleEntry
{
    private WorkScheduleEntry()
    {
    }

    public WorkScheduleEntry(Guid workScheduleId, DayOfWeek dayOfWeek, bool isDayOff, TimeOnly? openTime, TimeOnly? closeTime)
    {
        if (workScheduleId == Guid.Empty)
        {
            throw new ArgumentException("WorkScheduleId is required.", nameof(workScheduleId));
        }

        ValidateTimes(isDayOff, openTime, closeTime);
        var normalizedTimes = NormalizeTimes(isDayOff, openTime, closeTime);

        Id = Guid.NewGuid();
        WorkScheduleId = workScheduleId;
        DayOfWeek = dayOfWeek;
        IsDayOff = isDayOff;
        OpenTime = normalizedTimes.OpenTime;
        CloseTime = normalizedTimes.CloseTime;
    }

    public Guid Id { get; private set; }

    public Guid WorkScheduleId { get; private set; }

    public WorkSchedule WorkSchedule { get; private set; } = null!;

    public DayOfWeek DayOfWeek { get; private set; }

    public bool IsDayOff { get; private set; }

    public TimeOnly? OpenTime { get; private set; }

    public TimeOnly? CloseTime { get; private set; }

    public void Update(bool isDayOff, TimeOnly? openTime, TimeOnly? closeTime)
    {
        ValidateTimes(isDayOff, openTime, closeTime);
        var normalizedTimes = NormalizeTimes(isDayOff, openTime, closeTime);

        IsDayOff = isDayOff;
        OpenTime = normalizedTimes.OpenTime;
        CloseTime = normalizedTimes.CloseTime;
    }

    private static (TimeOnly? OpenTime, TimeOnly? CloseTime) NormalizeTimes(bool isDayOff, TimeOnly? openTime, TimeOnly? closeTime)
    {
        return isDayOff ? (null, null) : (openTime, closeTime);
    }

    private static void ValidateTimes(bool isDayOff, TimeOnly? openTime, TimeOnly? closeTime)
    {
        if (isDayOff)
        {
            return;
        }

        if (openTime.HasValue && closeTime.HasValue && openTime.Value >= closeTime.Value)
        {
            throw new ArgumentException("OpenTime must be before CloseTime.");
        }
    }
}