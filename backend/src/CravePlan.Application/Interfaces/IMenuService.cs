using CravePlan.Application.DTOs.Menus;
using Microsoft.AspNetCore.Http;

namespace CravePlan.Application.Interfaces;

public interface IMenuService
{
    Task<IReadOnlyList<MenuDto>> GetByRestaurantAsync(Guid restaurantId, Guid? ownerId, bool allowUnpublishedAccess);

    Task<MenuDto> CreateMenuAsync(Guid restaurantId, CreateMenuDto dto, Guid ownerId);

    Task<MenuDto> UpdateMenuAsync(Guid menuId, UpdateMenuDto dto, Guid ownerId);

    Task<MenuSectionDto> CreateMenuSectionAsync(Guid menuId, CreateMenuSectionDto dto, Guid ownerId);

    Task<MenuSectionDto> UpdateMenuSectionAsync(Guid sectionId, UpdateMenuSectionDto dto, Guid ownerId);

    Task DeleteSectionAsync(Guid sectionId, Guid ownerId);

    Task<IReadOnlyList<MenuSectionDto>> ReorderMenuSectionsAsync(Guid menuId, ReorderSectionsDto dto, Guid ownerId);

    Task<IReadOnlyList<MenuItemDto>> SaveMenuItemsAsync(Guid sectionId, SaveMenuItemsDto dto, Guid ownerId);

    Task<DishImageAssignmentDto> UploadDishImageAsync(Guid menuId, Guid menuItemId, IFormFile file, Guid ownerId);

    Task RemoveDishImageAsync(Guid menuId, Guid assignmentId, Guid ownerId);

    Task<IReadOnlyList<DishImageAssignmentDto>> GetMenuDishImagesAsync(Guid menuId, Guid? ownerId, bool allowUnpublishedAccess);
}