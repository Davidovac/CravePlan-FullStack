using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class OwnerPlanRepository : GenericRepository<OwnerPlan>, IOwnerPlanRepository
{
    public OwnerPlanRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public override async Task<OwnerPlan?> GetByIdAsync(Guid id)
    {
        return await DbContext.OwnerPlans
            .Include(ownerPlan => ownerPlan.Plan)
            .SingleOrDefaultAsync(ownerPlan => ownerPlan.Id == id);
    }

    public override async Task<IReadOnlyList<OwnerPlan>> GetAllAsync()
    {
        return await DbContext.OwnerPlans
            .Include(ownerPlan => ownerPlan.Plan)
            .ToListAsync();
    }

    public async Task<OwnerPlan?> GetActiveByOwnerIdAsync(Guid ownerId)
    {
        return await DbContext.OwnerPlans
            .Include(ownerPlan => ownerPlan.Plan)
            .SingleOrDefaultAsync(ownerPlan => ownerPlan.OwnerId == ownerId && ownerPlan.IsActive);
    }
}