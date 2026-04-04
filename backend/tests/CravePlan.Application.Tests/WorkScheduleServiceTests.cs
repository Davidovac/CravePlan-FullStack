using AutoMapper;
using CravePlan.Application.DTOs.WorkSchedules;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class WorkScheduleServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IWorkScheduleRepository _workScheduleRepository = Substitute.For<IWorkScheduleRepository>();

    public WorkScheduleServiceTests()
    {
        _unitOfWork.WorkSchedules.Returns(_workScheduleRepository);
    }

    [Fact]
    public async Task UpdateAsync_WhenEntryCountIsInvalid_ThrowsBadRequestException()
    {
        var schedule = new WorkSchedule(Guid.NewGuid());
        var service = CreateService();
        _workScheduleRepository.GetByRestaurantIdAsync(schedule.RestaurantId).Returns(schedule);

        var action = () => service.UpdateAsync(schedule.RestaurantId, new UpdateWorkScheduleDto
        {
            Entries = [new UpdateScheduleEntryRequest { EntryId = schedule.Entries[0].Id }],
        });

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task UpdateAsync_WhenTimeRangeIsInvalid_ThrowsBadRequestException()
    {
        var schedule = new WorkSchedule(Guid.NewGuid());
        var service = CreateService();
        _workScheduleRepository.GetByRestaurantIdAsync(schedule.RestaurantId).Returns(schedule);

        var action = () => service.UpdateAsync(schedule.RestaurantId, CreateUpdateDto(schedule, schedule.Entries.Select(entry =>
            new UpdateScheduleEntryRequest
            {
                EntryId = entry.Id,
                IsDayOff = false,
                OpenTime = entry.DayOfWeek == DayOfWeek.Monday ? new TimeOnly(18, 0) : new TimeOnly(9, 0),
                CloseTime = entry.DayOfWeek == DayOfWeek.Monday ? new TimeOnly(10, 0) : new TimeOnly(17, 0),
            }).ToArray()));

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task UpdateAsync_WhenRequestIsValid_UpdatesEntriesAnnouncementAndCommits()
    {
        var schedule = new WorkSchedule(Guid.NewGuid());
        var service = CreateService();
        _workScheduleRepository.GetByRestaurantIdAsync(schedule.RestaurantId).Returns(schedule);

        var result = await service.UpdateAsync(schedule.RestaurantId, CreateUpdateDto(schedule, schedule.Entries.Select(entry =>
            new UpdateScheduleEntryRequest
            {
                EntryId = entry.Id,
                IsDayOff = entry.DayOfWeek == DayOfWeek.Sunday,
                OpenTime = entry.DayOfWeek == DayOfWeek.Sunday ? new TimeOnly(8, 0) : new TimeOnly(9, 0),
                CloseTime = entry.DayOfWeek == DayOfWeek.Sunday ? new TimeOnly(12, 0) : new TimeOnly(17, 0),
            }).ToArray(), "Holiday hours in effect."));

        Assert.NotNull(result);
        Assert.Equal("Holiday hours in effect.", result!.Announcement);
        Assert.Equal(7, result.Entries.Count);
        Assert.All(result.Entries.Where(entry => entry.DayName != DayOfWeek.Sunday.ToString()), entry =>
        {
            Assert.False(entry.IsDayOff);
            Assert.Equal(new TimeOnly(9, 0), entry.OpenTime);
            Assert.Equal(new TimeOnly(17, 0), entry.CloseTime);
        });
        var sunday = Assert.Single(result.Entries, entry => entry.DayName == DayOfWeek.Sunday.ToString());
        Assert.True(sunday.IsDayOff);
        Assert.Null(sunday.OpenTime);
        Assert.Null(sunday.CloseTime);
        await _unitOfWork.Received(1).CommitAsync();
    }

    private IWorkScheduleService CreateService()
    {
        return new WorkScheduleService(_unitOfWork, _mapper);
    }

    private static UpdateWorkScheduleDto CreateUpdateDto(
        WorkSchedule schedule,
        IReadOnlyList<UpdateScheduleEntryRequest> entries,
        string? announcement = null)
    {
        return new UpdateWorkScheduleDto
        {
            Announcement = announcement,
            Entries = entries,
        };
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RestaurantMappingProfile>();
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}