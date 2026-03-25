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

    public async Task<OwnerPlan?> GetActiveByOwnerIdAsync(Guid ownerId)
    {
        return await DbContext.OwnerPlans.SingleOrDefaultAsync(ownerPlan => ownerPlan.OwnerId == ownerId && ownerPlan.IsActive);
    }
}