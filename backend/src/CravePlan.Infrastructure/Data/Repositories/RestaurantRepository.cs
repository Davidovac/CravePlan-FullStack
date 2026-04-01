using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class RestaurantRepository : GenericRepository<Restaurant>, IRestaurantRepository
{
    public RestaurantRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public override async Task<Restaurant?> GetByIdAsync(Guid id)
    {
        return await DbContext.Restaurants
            .Include(restaurant => restaurant.WorkSchedule)
                .ThenInclude(workSchedule => workSchedule.Entries)
            .Include(restaurant => restaurant.RestaurantTags)
                .ThenInclude(restaurantTag => restaurantTag.Tag)
                    .ThenInclude(tag => tag!.TagType)
            .Include(restaurant => restaurant.RestaurantTags)
                .ThenInclude(restaurantTag => restaurantTag.CustomTagType)
            .SingleOrDefaultAsync(restaurant => restaurant.Id == id);
    }

    public override async Task<IReadOnlyList<Restaurant>> GetAllAsync()
    {
        return await DbContext.Restaurants
            .Include(restaurant => restaurant.WorkSchedule)
                .ThenInclude(workSchedule => workSchedule.Entries)
            .Include(restaurant => restaurant.RestaurantTags)
                .ThenInclude(restaurantTag => restaurantTag.Tag)
                    .ThenInclude(tag => tag!.TagType)
            .Include(restaurant => restaurant.RestaurantTags)
                .ThenInclude(restaurantTag => restaurantTag.CustomTagType)
            .ToListAsync();
    }

    public async Task<int> CountByOwnerIdAsync(Guid ownerId)
    {
        return await DbContext.Restaurants.CountAsync(restaurant => restaurant.OwnerId == ownerId);
    }

    public async Task<IReadOnlyList<Restaurant>> GetPublicListAsync(int page, int pageSize)
    {
        var skip = Math.Max(page - 1, 0) * Math.Max(pageSize, 1);
        return await DbContext.Restaurants
            .Include(restaurant => restaurant.WorkSchedule)
                .ThenInclude(workSchedule => workSchedule.Entries)
            .Include(restaurant => restaurant.RestaurantTags)
                .ThenInclude(restaurantTag => restaurantTag.Tag)
                    .ThenInclude(tag => tag!.TagType)
            .Include(restaurant => restaurant.RestaurantTags)
                .ThenInclude(restaurantTag => restaurantTag.CustomTagType)
            .Where(restaurant => restaurant.IsPublished && !restaurant.IsSuspended)
            .OrderBy(restaurant => restaurant.Name)
            .Skip(skip)
            .Take(Math.Max(pageSize, 1))
            .ToListAsync();
    }
}