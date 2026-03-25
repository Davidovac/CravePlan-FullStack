namespace CravePlan.Domain.Entities;

public sealed class WorkSchedule
{
    private readonly List<WorkScheduleEntry> _entries = [];

    private WorkSchedule()
    {
    }

    public WorkSchedule(Guid restaurantId)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("RestaurantId is required.", nameof(restaurantId));
        }

        Id = Guid.NewGuid();
        RestaurantId = restaurantId;

        foreach (var dayOfWeek in Enum.GetValues<DayOfWeek>())
        {
            _entries.Add(new WorkScheduleEntry(Id, dayOfWeek, false, null, null));
        }
    }

    public Guid Id { get; private set; }

    public Guid RestaurantId { get; private set; }

    public Restaurant Restaurant { get; private set; } = null!;

    public IReadOnlyList<WorkScheduleEntry> Entries => _entries;
}