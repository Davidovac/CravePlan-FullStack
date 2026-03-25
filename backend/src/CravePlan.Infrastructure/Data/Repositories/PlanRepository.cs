using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }
}