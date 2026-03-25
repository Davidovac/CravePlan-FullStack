using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class MenuRepository : GenericRepository<Menu>, IMenuRepository
{
    public MenuRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<int> CountByRestaurantIdAsync(Guid restaurantId)
    {
        return await DbContext.Menus.CountAsync(menu => menu.RestaurantId == restaurantId);
    }
}