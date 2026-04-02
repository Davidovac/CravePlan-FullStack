using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IMenuRepository : IGenericRepository<Menu>
{
    Task<int> CountByRestaurantIdAsync(Guid restaurantId);

    Task<IReadOnlyList<Menu>> GetByRestaurantIdAsync(Guid restaurantId);

    Task<MenuSection?> GetSectionByIdAsync(Guid sectionId);

    Task<IReadOnlyList<MenuSection>> GetSectionsByMenuIdAsync(Guid menuId);

    Task<MenuItem?> GetMenuItemByIdAsync(Guid itemId);

    Task DeleteSectionAsync(Guid sectionId);

    Task AddSectionAsync(MenuSection section);

    Task AddMenuItemAsync(MenuItem item);
}