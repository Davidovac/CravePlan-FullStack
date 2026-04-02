using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class DishImageAssignmentRepository : GenericRepository<DishImageAssignment>, IDishImageAssignmentRepository
{
    public DishImageAssignmentRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public override async Task<DishImageAssignment?> GetByIdAsync(Guid id)
    {
        return await DbContext.DishImageAssignments
            .Include(assignment => assignment.DishImage)
            .Include(assignment => assignment.MenuItem)
            .SingleOrDefaultAsync(assignment => assignment.Id == id);
    }

    public async Task<IReadOnlyList<DishImageAssignment>> GetByMenuAsync(Guid menuId)
    {
        return await DbContext.DishImageAssignments
            .Include(assignment => assignment.DishImage)
            .Include(assignment => assignment.MenuItem)
            .Where(assignment => assignment.MenuId == menuId)
            .OrderBy(assignment => assignment.Order)
            .ToListAsync();
    }

    public async Task<int> CountByDishImageIdAsync(Guid dishImageId)
    {
        return await DbContext.DishImageAssignments.CountAsync(assignment => assignment.DishImageId == dishImageId);
    }

    public async Task<int> GetNextOrderAsync(Guid menuItemId)
    {
        var currentCount = await DbContext.DishImageAssignments.CountAsync(assignment => assignment.MenuItemId == menuItemId);
        return currentCount + 1;
    }
}