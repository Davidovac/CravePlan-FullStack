using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IDishImageAssignmentRepository : IGenericRepository<DishImageAssignment>
{
    Task<IReadOnlyList<DishImageAssignment>> GetByMenuAsync(Guid menuId);

    Task<int> CountByDishImageIdAsync(Guid dishImageId);

    Task<int> GetNextOrderAsync(Guid menuItemId);
}