using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IOwnerPlanRepository : IGenericRepository<OwnerPlan>
{
    Task<OwnerPlan?> GetActiveByOwnerIdAsync(Guid ownerId);
}