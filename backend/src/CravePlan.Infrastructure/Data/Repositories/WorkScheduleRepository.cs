using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class WorkScheduleRepository : IWorkScheduleRepository
{
    private readonly ApplicationDbContext _dbContext;

    public WorkScheduleRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkSchedule?> GetByRestaurantIdAsync(Guid restaurantId)
    {
        return await _dbContext.WorkSchedules
            .Include(workSchedule => workSchedule.Entries)
            .SingleOrDefaultAsync(workSchedule => workSchedule.RestaurantId == restaurantId);
    }
}