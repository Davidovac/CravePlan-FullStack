using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IWorkScheduleRepository
{
    Task<WorkSchedule?> GetByRestaurantIdAsync(Guid restaurantId);
}