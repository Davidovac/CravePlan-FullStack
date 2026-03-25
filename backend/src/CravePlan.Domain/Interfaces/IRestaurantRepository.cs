using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IRestaurantRepository : IGenericRepository<Restaurant>
{
    Task<int> CountByOwnerIdAsync(Guid ownerId);

    Task<IReadOnlyList<Restaurant>> GetPublicListAsync(int page, int pageSize);
}