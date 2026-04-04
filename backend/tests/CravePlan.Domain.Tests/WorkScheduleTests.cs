using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests;

public sealed class WorkScheduleTests
{
    [Fact]
    public void UpdateAnnouncement_SetsProvidedValue()
    {
        var schedule = new WorkSchedule(Guid.NewGuid());

        schedule.UpdateAnnouncement("Closed for renovation.");

        Assert.Equal("Closed for renovation.", schedule.Announcement);
    }

    [Fact]
    public void UpdateAnnouncement_AcceptsNull()
    {
        var schedule = new WorkSchedule(Guid.NewGuid());
        schedule.UpdateAnnouncement("Temporary notice");

        schedule.UpdateAnnouncement(null);

        Assert.Null(schedule.Announcement);
    }
}