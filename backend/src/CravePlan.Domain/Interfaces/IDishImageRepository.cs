using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IDishImageRepository : IGenericRepository<DishImage>
{
    Task<IReadOnlyList<DishImage>> GetByMenuAsync(Guid menuId);

    Task<IReadOnlyList<DishImage>> GetByMenuItemAsync(Guid menuItemId);
}