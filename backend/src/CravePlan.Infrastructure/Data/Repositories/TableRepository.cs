using CravePlan.Domain.Entities;
using CravePlan.Domain.Enums;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class TableRepository : GenericRepository<Table>, ITableRepository
{
    public TableRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<int> CountByPlacementAsync(Guid restaurantId, TablePlacement placement)
    {
        return await DbContext.Tables.CountAsync(table => table.RestaurantId == restaurantId && table.PlacedAt == placement);
    }

    public async Task<IReadOnlyList<Table>> GetByRestaurantIdAsync(Guid restaurantId)
    {
        return await DbContext.Tables
            .Where(table => table.RestaurantId == restaurantId)
            .OrderBy(table => table.Code)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Table>> GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement)
    {
        return await DbContext.Tables
            .Where(table => table.RestaurantId == restaurantId && table.PlacedAt == placement)
            .OrderBy(table => table.Code)
            .ToListAsync();
    }
}