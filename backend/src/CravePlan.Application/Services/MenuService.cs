using CravePlan.Application.DTOs.Menus;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CravePlan.Application.Services;

public sealed class MenuService : IMenuService
{
    private const string DefaultSectionName = "Main";
    private readonly IImageStorageService _imageStorageService;
    private readonly IUnitOfWork _unitOfWork;

    public MenuService(IUnitOfWork unitOfWork, IImageStorageService imageStorageService)
    {
        _unitOfWork = unitOfWork;
        _imageStorageService = imageStorageService;
    }

    public async Task<IReadOnlyList<MenuDto>> GetByRestaurantAsync(Guid restaurantId, Guid? ownerId, bool allowUnpublishedAccess)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(restaurantId)
            ?? throw new NotFoundException($"Restaurant with id '{restaurantId}' was not found.");

        EnsureRestaurantAccess(restaurant, ownerId, allowUnpublishedAccess);

        var menus = await _unitOfWork.Menus.GetByRestaurantIdAsync(restaurantId);
        return menus.Select(MapMenu).ToArray();
    }

    public async Task<MenuDto> CreateMenuAsync(Guid restaurantId, CreateMenuDto dto, Guid ownerId)
    {
        var name = NormalizeName(dto.Name, "Menu name is required.");
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(restaurantId)
            ?? throw new NotFoundException($"Restaurant with id '{restaurantId}' was not found.");

        EnsureOwnership(restaurant.OwnerId, ownerId, "You do not have access to manage this restaurant.");

        var activePlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(ownerId)
            ?? throw new BusinessRuleViolationException("Owner does not have an active plan.");

        var existingMenuCount = await _unitOfWork.Menus.CountByRestaurantIdAsync(restaurantId);
        if (existingMenuCount >= activePlan.MaxMenusPerRestaurant)
        {
            throw new BusinessRuleViolationException("Menu limit reached for current plan. Upgrade to add more menus.");
        }

        var menu = new Menu(restaurantId, name);
        await _unitOfWork.Menus.AddAsync(menu);
        await _unitOfWork.Menus.AddSectionAsync(new MenuSection(menu.Id, DefaultSectionName, 1));
        await _unitOfWork.CommitAsync();

        var savedMenu = await _unitOfWork.Menus.GetByIdAsync(menu.Id)
            ?? throw new NotFoundException($"Menu with id '{menu.Id}' was not found after creation.");

        return MapMenu(savedMenu);
    }

    public async Task<MenuDto> UpdateMenuAsync(Guid menuId, UpdateMenuDto dto, Guid ownerId)
    {
        var menu = await _unitOfWork.Menus.GetByIdAsync(menuId)
            ?? throw new NotFoundException($"Menu with id '{menuId}' was not found.");

        EnsureOwnership(menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this menu.");

        if (dto.Name is not null)
        {
            menu.Update(NormalizeName(dto.Name, "Menu name is required."));
        }

        if (dto.PhotosPriority.HasValue)
        {
            menu.SetPhotosPriority(dto.PhotosPriority.Value);
        }

        await _unitOfWork.Menus.UpdateAsync(menu);
        await _unitOfWork.CommitAsync();

        var updatedMenu = await _unitOfWork.Menus.GetByIdAsync(menu.Id)
            ?? throw new NotFoundException($"Menu with id '{menu.Id}' was not found after update.");

        return MapMenu(updatedMenu);
    }

    public async Task<MenuSectionDto> CreateMenuSectionAsync(Guid menuId, CreateMenuSectionDto dto, Guid ownerId)
    {
        var name = NormalizeName(dto.Name, "Section name is required.");
        var menu = await _unitOfWork.Menus.GetByIdAsync(menuId)
            ?? throw new NotFoundException($"Menu with id '{menuId}' was not found.");

        EnsureOwnership(menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this menu.");
        EnsureUniqueSectionName(menu.Sections, name, null);

        var nextPriorityNumber = menu.Sections.Count == 0
            ? 1
            : menu.Sections.Max(section => section.PriorityNumber) + 1;

        var section = new MenuSection(menuId, name, nextPriorityNumber);
        await _unitOfWork.Menus.AddSectionAsync(section);
        await _unitOfWork.CommitAsync();

        var savedSection = await _unitOfWork.Menus.GetSectionByIdAsync(section.Id)
            ?? throw new NotFoundException($"Section with id '{section.Id}' was not found after creation.");

        return MapSection(savedSection);
    }

    public async Task<MenuSectionDto> UpdateMenuSectionAsync(Guid sectionId, UpdateMenuSectionDto dto, Guid ownerId)
    {
        var section = await _unitOfWork.Menus.GetSectionByIdAsync(sectionId)
            ?? throw new NotFoundException($"Section with id '{sectionId}' was not found.");

        EnsureOwnership(section.Menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this section.");

        var updatedName = NormalizeName(dto.Name, "Section name is required.");
        var menu = await _unitOfWork.Menus.GetByIdAsync(section.MenuId)
            ?? throw new NotFoundException($"Menu with id '{section.MenuId}' was not found.");

        EnsureUniqueSectionName(menu.Sections, updatedName, section.Id);

        section.Update(updatedName);
        await _unitOfWork.CommitAsync();

        var updatedSection = await _unitOfWork.Menus.GetSectionByIdAsync(sectionId)
            ?? throw new NotFoundException($"Section with id '{sectionId}' was not found after update.");

        return MapSection(updatedSection);
    }

    public async Task DeleteSectionAsync(Guid sectionId, Guid ownerId)
    {
        var section = await _unitOfWork.Menus.GetSectionByIdAsync(sectionId)
            ?? throw new NotFoundException($"Section with id '{sectionId}' was not found.");

        EnsureOwnership(section.Menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this section.");

        await _unitOfWork.Menus.DeleteSectionAsync(sectionId);
        await _unitOfWork.CommitAsync();
    }

    public async Task<IReadOnlyList<MenuSectionDto>> ReorderMenuSectionsAsync(Guid menuId, ReorderSectionsDto dto, Guid ownerId)
    {
        if (dto.SectionIds.Count == 0)
        {
            throw new BadRequestException("At least one section id is required.");
        }

        var menu = await _unitOfWork.Menus.GetByIdAsync(menuId)
            ?? throw new NotFoundException($"Menu with id '{menuId}' was not found.");

        EnsureOwnership(menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this menu.");

        var existingSectionIds = menu.Sections.Select(section => section.Id).OrderBy(id => id).ToArray();
        var requestedSectionIds = dto.SectionIds.OrderBy(id => id).ToArray();

        if (!existingSectionIds.SequenceEqual(requestedSectionIds))
        {
            throw new BadRequestException("SectionIds must contain the full set of section ids for the menu.");
        }

        for (var index = 0; index < dto.SectionIds.Count; index++)
        {
            var section = menu.Sections.Single(section => section.Id == dto.SectionIds[index]);
            section.SetPriorityNumber(index + 1);
        }

        await _unitOfWork.CommitAsync();

        var sections = await _unitOfWork.Menus.GetSectionsByMenuIdAsync(menuId);
        return sections.Select(MapSection).ToArray();
    }

    public async Task<IReadOnlyList<MenuItemDto>> SaveMenuItemsAsync(Guid sectionId, SaveMenuItemsDto dto, Guid ownerId)
    {
        if (dto.Items.Count == 0)
        {
            throw new BadRequestException("At least one menu item is required.");
        }

        var section = await _unitOfWork.Menus.GetSectionByIdAsync(sectionId)
            ?? throw new NotFoundException($"Section with id '{sectionId}' was not found.");

        EnsureOwnership(section.Menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this section.");

        var existingItems = section.Items.ToDictionary(item => item.Id);

        foreach (var row in dto.Items)
        {
            var itemName = NormalizeName(row.Name, "Menu item name is required.");
            if (row.Price < 0)
            {
                throw new BadRequestException("Menu item price cannot be negative.");
            }

            if (row.Id.HasValue)
            {
                if (!existingItems.TryGetValue(row.Id.Value, out var existingItem))
                {
                    throw new BadRequestException("One or more menu items do not belong to this section.");
                }

                existingItem.Update(
                    itemName,
                    existingItem.Description,
                    row.Price,
                    existingItem.IsAvailable,
                    existingItem.Images,
                    existingItem.DietaryFlags,
                    existingItem.Allergens,
                    existingItem.SKU);

                continue;
            }

            await _unitOfWork.Menus.AddMenuItemAsync(new MenuItem(
                sectionId,
                itemName,
                description: null,
                row.Price,
                isAvailable: true,
                images: [],
                dietaryFlags: [],
                allergens: [],
                sku: null));
        }

        await _unitOfWork.CommitAsync();

        var updatedSection = await _unitOfWork.Menus.GetSectionByIdAsync(sectionId)
            ?? throw new NotFoundException($"Section with id '{sectionId}' was not found after save.");

        return updatedSection.Items.Select(MapItem).ToArray();
    }

    public async Task<DishImageAssignmentDto> UploadDishImageAsync(Guid menuId, Guid menuItemId, IFormFile file, Guid ownerId)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length == 0)
        {
            throw new BadRequestException("An image file is required.");
        }

        var menu = await _unitOfWork.Menus.GetByIdAsync(menuId)
            ?? throw new NotFoundException($"Menu with id '{menuId}' was not found.");

        EnsureOwnership(menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this menu.");

        var item = menu.Sections.SelectMany(section => section.Items).SingleOrDefault(candidate => candidate.Id == menuItemId);
        if (item is null)
        {
            var existingItem = await _unitOfWork.Menus.GetMenuItemByIdAsync(menuItemId);
            if (existingItem is null)
            {
                throw new NotFoundException($"Menu item with id '{menuItemId}' was not found.");
            }

            throw new BusinessRuleViolationException("The selected menu item does not belong to the provided menu.");
        }

        var imageUrl = await _imageStorageService.SaveDishImageAsync(file, menuId);
        var dishImage = await _unitOfWork.DishImages.AddAsync(new DishImage(imageUrl, Path.GetFileName(file.FileName)));
        var nextOrder = await _unitOfWork.DishImageAssignments.GetNextOrderAsync(menuItemId);
        var assignment = await _unitOfWork.DishImageAssignments.AddAsync(new DishImageAssignment(menuId, menuItemId, dishImage.Id, nextOrder));
        await _unitOfWork.CommitAsync();

        return MapDishImageAssignment(assignment, dishImage, item.Name);
    }

    public async Task RemoveDishImageAsync(Guid menuId, Guid assignmentId, Guid ownerId)
    {
        var menu = await _unitOfWork.Menus.GetByIdAsync(menuId)
            ?? throw new NotFoundException($"Menu with id '{menuId}' was not found.");

        EnsureOwnership(menu.Restaurant.OwnerId, ownerId, "You do not have access to manage this menu.");

        var assignment = await _unitOfWork.DishImageAssignments.GetByIdAsync(assignmentId)
            ?? throw new NotFoundException($"Dish image assignment with id '{assignmentId}' was not found.");

        if (assignment.MenuId != menuId)
        {
            throw new NotFoundException($"Dish image assignment with id '{assignmentId}' was not found for menu '{menuId}'.");
        }

        var assignmentCount = await _unitOfWork.DishImageAssignments.CountByDishImageIdAsync(assignment.DishImageId);

        await _unitOfWork.DishImageAssignments.DeleteAsync(assignmentId);

        if (assignmentCount <= 1)
        {
            await _unitOfWork.DishImages.DeleteAsync(assignment.DishImageId);
            await _imageStorageService.DeleteAsync(assignment.DishImage.Url);
        }

        await _unitOfWork.CommitAsync();
    }

    public async Task<IReadOnlyList<DishImageAssignmentDto>> GetMenuDishImagesAsync(Guid menuId, Guid? ownerId, bool allowUnpublishedAccess)
    {
        var menu = await _unitOfWork.Menus.GetByIdAsync(menuId)
            ?? throw new NotFoundException($"Menu with id '{menuId}' was not found.");

        EnsureRestaurantAccess(menu.Restaurant, ownerId, allowUnpublishedAccess);

        var assignments = await _unitOfWork.DishImageAssignments.GetByMenuAsync(menuId);
        return assignments.Select(MapDishImageAssignment).ToArray();
    }

    private static void EnsureOwnership(Guid actualOwnerId, Guid requestedOwnerId, string message)
    {
        if (actualOwnerId != requestedOwnerId)
        {
            throw new ForbiddenException(message);
        }
    }

    private static void EnsureRestaurantAccess(Restaurant restaurant, Guid? ownerId, bool allowUnpublishedAccess)
    {
        if (!restaurant.IsPublished || restaurant.IsSuspended)
        {
            if (!allowUnpublishedAccess || ownerId != restaurant.OwnerId)
            {
                throw new ForbiddenException("You do not have access to view menus for this restaurant.");
            }
        }
    }

    private static string NormalizeName(string value, string errorMessage)
    {
        var trimmedValue = value?.Trim();
        if (string.IsNullOrWhiteSpace(trimmedValue))
        {
            throw new BadRequestException(errorMessage);
        }

        return trimmedValue;
    }

    private static void EnsureUniqueSectionName(IReadOnlyList<MenuSection> sections, string requestedName, Guid? currentSectionId)
    {
        var exists = sections.Any(section =>
            section.Id != currentSectionId
            && string.Equals(section.Name, requestedName, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            throw new BadRequestException("A section with the same name already exists in this menu.");
        }
    }

    private static MenuDto MapMenu(Menu menu)
    {
        return new MenuDto
        {
            Id = menu.Id,
            RestaurantId = menu.RestaurantId,
            Name = menu.Name,
            PhotosPriority = menu.PhotosPriority,
            Sections = menu.Sections
                .OrderBy(section => section.PriorityNumber)
                .ThenBy(section => section.Name)
                .Select(MapSection)
                .ToArray(),
        };
    }

    private static MenuSectionDto MapSection(MenuSection section)
    {
        return new MenuSectionDto
        {
            Id = section.Id,
            MenuId = section.MenuId,
            Name = section.Name,
            PriorityNumber = section.PriorityNumber,
            Items = section.Items.Select(MapItem).ToArray(),
        };
    }

    private static MenuItemDto MapItem(MenuItem item)
    {
        return new MenuItemDto
        {
            Id = item.Id,
            MenuSectionId = item.MenuSectionId,
            Name = item.Name,
            Description = item.Description,
            Price = item.Price,
            IsAvailable = item.IsAvailable,
            Images = item.Images.ToArray(),
            DietaryFlags = item.DietaryFlags.ToArray(),
            Allergens = item.Allergens
                .Select(allergen => new AllergenDto
                {
                    Name = allergen.Name,
                    Ingredient = allergen.Ingredient,
                })
                .ToArray(),
            Sku = item.SKU,
        };
    }

    private static DishImageAssignmentDto MapDishImageAssignment(DishImageAssignment assignment)
    {
        return MapDishImageAssignment(assignment, assignment.DishImage, assignment.MenuItem.Name);
    }

    private static DishImageAssignmentDto MapDishImageAssignment(DishImageAssignment assignment, DishImage dishImage, string menuItemName)
    {
        return new DishImageAssignmentDto
        {
            Id = assignment.Id,
            MenuId = assignment.MenuId,
            MenuItemId = assignment.MenuItemId,
            MenuItemName = menuItemName,
            DishImage = new DishImageDto
            {
                Id = dishImage.Id,
                Url = dishImage.Url,
                FileName = dishImage.FileName,
                UploadedAt = dishImage.UploadedAt,
            },
            Order = assignment.Order,
        };
    }
}