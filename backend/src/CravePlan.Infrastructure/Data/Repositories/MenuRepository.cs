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

    public override async Task<Menu?> GetByIdAsync(Guid id)
    {
        return await CreateDetailedQuery()
            .SingleOrDefaultAsync(menu => menu.Id == id);
    }

    public async Task<IReadOnlyList<Menu>> GetByRestaurantIdAsync(Guid restaurantId)
    {
        return await CreateDetailedQuery()
            .Where(menu => menu.RestaurantId == restaurantId)
            .OrderBy(menu => menu.Name)
            .ToListAsync();
    }

    public async Task<int> CountByRestaurantIdAsync(Guid restaurantId)
    {
        return await DbContext.Menus.CountAsync(menu => menu.RestaurantId == restaurantId);
    }

    public async Task<MenuSection?> GetSectionByIdAsync(Guid sectionId)
    {
        return await DbContext.MenuSections
            .Include(section => section.Items)
            .Include(section => section.Menu)
                .ThenInclude(menu => menu.Restaurant)
            .SingleOrDefaultAsync(section => section.Id == sectionId);
    }

    public async Task<IReadOnlyList<MenuSection>> GetSectionsByMenuIdAsync(Guid menuId)
    {
        return await DbContext.MenuSections
            .Include(section => section.Items)
            .Where(section => section.MenuId == menuId)
            .OrderBy(section => section.PriorityNumber)
            .ThenBy(section => section.Name)
            .ToListAsync();
    }

    public async Task<MenuItem?> GetMenuItemByIdAsync(Guid itemId)
    {
        return await DbContext.MenuItems
            .Include(item => item.MenuSection)
                .ThenInclude(section => section.Menu)
                    .ThenInclude(menu => menu.Restaurant)
            .SingleOrDefaultAsync(item => item.Id == itemId);
    }

    public async Task DeleteSectionAsync(Guid sectionId)
    {
        var section = await DbContext.MenuSections.FindAsync(sectionId);
        if (section is null)
        {
            return;
        }

        DbContext.MenuSections.Remove(section);
    }

    public async Task AddSectionAsync(MenuSection section)
    {
        await DbContext.MenuSections.AddAsync(section);
    }

    public async Task AddMenuItemAsync(MenuItem item)
    {
        await DbContext.MenuItems.AddAsync(item);
    }

    private IQueryable<Menu> CreateDetailedQuery()
    {
        return DbContext.Menus
            .Include(menu => menu.Restaurant)
            .Include(menu => menu.Sections)
                .ThenInclude(section => section.Items);
    }
}