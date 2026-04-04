using CravePlan.Application.DTOs.WorkSchedules;

namespace CravePlan.Application.Interfaces;

public interface IWorkScheduleService
{
    Task<WorkScheduleDto?> GetByRestaurantIdAsync(Guid restaurantId);

    Task<WorkScheduleDto?> UpdateAsync(Guid restaurantId, UpdateWorkScheduleDto dto);
}