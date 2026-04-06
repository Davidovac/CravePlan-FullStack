using CravePlan.Domain.Entities;
using CravePlan.Domain.Enums;

namespace CravePlan.Domain.Interfaces;

public interface ITableRepository : IGenericRepository<Table>
{
    Task<int> CountByPlacementAsync(Guid restaurantId, TablePlacement placement);
    Task<IReadOnlyList<Table>> GetByRestaurantIdAsync(Guid restaurantId);
    Task<IReadOnlyList<Table>> GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement);
}