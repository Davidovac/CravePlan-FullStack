using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IPlanRepository : IGenericRepository<Plan>
{
	Task<IReadOnlyList<Plan>> GetAllActiveAsync();
}