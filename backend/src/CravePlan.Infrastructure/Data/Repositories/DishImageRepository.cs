using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class DishImageRepository : GenericRepository<DishImage>, IDishImageRepository
{
    public DishImageRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<DishImage>> GetByMenuAsync(Guid menuId)
    {
        return await DbContext.DishImageAssignments
            .Where(assignment => assignment.MenuId == menuId)
            .Include(assignment => assignment.DishImage)
            .OrderBy(assignment => assignment.Order)
            .Select(assignment => assignment.DishImage)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<DishImage>> GetByMenuItemAsync(Guid menuItemId)
    {
        return await DbContext.DishImageAssignments
            .Where(assignment => assignment.MenuItemId == menuItemId)
            .Include(assignment => assignment.DishImage)
            .OrderBy(assignment => assignment.Order)
            .Select(assignment => assignment.DishImage)
            .ToListAsync();
    }
}