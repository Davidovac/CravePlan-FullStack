using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IMenuRepository : IGenericRepository<Menu>
{
    Task<int> CountByRestaurantIdAsync(Guid restaurantId);
}