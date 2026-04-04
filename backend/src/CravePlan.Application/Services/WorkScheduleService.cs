using AutoMapper;
using CravePlan.Application.DTOs.WorkSchedules;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class WorkScheduleService : IWorkScheduleService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public WorkScheduleService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<WorkScheduleDto?> GetByRestaurantIdAsync(Guid restaurantId)
    {
        var schedule = await _unitOfWork.WorkSchedules.GetByRestaurantIdAsync(restaurantId);
        return schedule is null ? null : _mapper.Map<WorkScheduleDto>(schedule);
    }

    public async Task<WorkScheduleDto?> UpdateAsync(Guid restaurantId, UpdateWorkScheduleDto dto)
    {
        var schedule = await _unitOfWork.WorkSchedules.GetByRestaurantIdAsync(restaurantId);
        if (schedule is null)
        {
            return null;
        }

        ValidateRequest(schedule, dto);

        var entriesById = dto.Entries.ToDictionary(entry => entry.EntryId);

        foreach (var scheduleEntry in schedule.Entries)
        {
            var requestEntry = entriesById[scheduleEntry.Id];
            scheduleEntry.Update(requestEntry.IsDayOff, requestEntry.OpenTime, requestEntry.CloseTime);
        }

        schedule.UpdateAnnouncement(dto.Announcement);

        await _unitOfWork.CommitAsync();

        return _mapper.Map<WorkScheduleDto>(schedule);
    }

    private static void ValidateRequest(WorkSchedule schedule, UpdateWorkScheduleDto dto)
    {
        if (dto.Entries.Count != 7 || dto.Entries.Count != schedule.Entries.Count)
        {
            throw new BadRequestException("All 7 entries must be provided.");
        }

        if (dto.Announcement is { Length: > 500 })
        {
            throw new BadRequestException("Announcement must be 500 characters or fewer.");
        }

        var scheduleEntryIds = schedule.Entries.Select(entry => entry.Id).ToHashSet();
        var requestEntryIds = new HashSet<Guid>();

        foreach (var entry in dto.Entries)
        {
            if (!requestEntryIds.Add(entry.EntryId) || !scheduleEntryIds.Contains(entry.EntryId))
            {
                throw new BadRequestException("One or more schedule entries do not belong to this restaurant.");
            }

            if (entry.IsDayOff)
            {
                continue;
            }

            if (entry.OpenTime.HasValue && entry.CloseTime.HasValue && entry.OpenTime.Value >= entry.CloseTime.Value)
            {
                throw new BadRequestException("Close Time must be after Open Time.");
            }
        }
    }
}