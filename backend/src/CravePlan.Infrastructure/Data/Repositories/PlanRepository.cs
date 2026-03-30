using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Plan>> GetAllActiveAsync()
    {
        return await DbContext.Plans
            .Where(plan => plan.IsActive)
            .OrderBy(plan => plan.Price)
            .ToArrayAsync();
    }
}