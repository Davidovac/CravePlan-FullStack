using System.Reflection;
using System.Text.Json;
using CravePlan.Application.DTOs.Menus;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace CravePlan.Application.Tests.Services;

public sealed class MenuServiceTests
{
    private readonly IDishImageAssignmentRepository _dishImageAssignmentRepository = Substitute.For<IDishImageAssignmentRepository>();
    private readonly IDishImageRepository _dishImageRepository = Substitute.For<IDishImageRepository>();
    private readonly IImageStorageService _imageStorageService = Substitute.For<IImageStorageService>();
    private readonly IMenuRepository _menuRepository = Substitute.For<IMenuRepository>();
    private readonly IOwnerPlanRepository _ownerPlanRepository = Substitute.For<IOwnerPlanRepository>();
    private readonly IRestaurantRepository _restaurantRepository = Substitute.For<IRestaurantRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public MenuServiceTests()
    {
        _unitOfWork.DishImageAssignments.Returns(_dishImageAssignmentRepository);
        _unitOfWork.DishImages.Returns(_dishImageRepository);
        _unitOfWork.Menus.Returns(_menuRepository);
        _unitOfWork.OwnerPlans.Returns(_ownerPlanRepository);
        _unitOfWork.Restaurants.Returns(_restaurantRepository);
    }

    [Fact]
    public async Task CreateMenuAsync_WhenPlanLimitReached_ThrowsBusinessRuleViolationException()
    {
        var ownerId = Guid.NewGuid();
        var restaurant = CreateRestaurant(ownerId);
        var service = CreateService();

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(ownerId).Returns(CreateOwnerPlan(ownerId, maxMenusPerRestaurant: 1));
        _menuRepository.CountByRestaurantIdAsync(restaurant.Id).Returns(1);

        var action = () => service.CreateMenuAsync(restaurant.Id, new CreateMenuDto { Name = "Lunch" }, ownerId);

        await Assert.ThrowsAsync<BusinessRuleViolationException>(action);
    }

    [Fact]
    public async Task CreateMenuAsync_WhenSuccessful_ReturnsMenuWithMainSection()
    {
        var ownerId = Guid.NewGuid();
        var restaurant = CreateRestaurant(ownerId);
        var service = CreateService();
        Menu? createdMenu = null;

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(ownerId).Returns(CreateOwnerPlan(ownerId, maxMenusPerRestaurant: 3));
        _menuRepository.CountByRestaurantIdAsync(restaurant.Id).Returns(0);
        _menuRepository.AddAsync(Arg.Any<Menu>()).Returns(call =>
        {
            createdMenu = call.Arg<Menu>();
            SetPrivateProperty(createdMenu, nameof(Menu.Restaurant), restaurant);
            return createdMenu;
        });
        _menuRepository.AddSectionAsync(Arg.Any<MenuSection>()).Returns(call =>
        {
            AttachSection(createdMenu!, call.Arg<MenuSection>());
            return Task.CompletedTask;
        });
        _menuRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(_ => createdMenu);

        var result = await service.CreateMenuAsync(restaurant.Id, new CreateMenuDto { Name = "Lunch" }, ownerId);

        Assert.Equal("Lunch", result.Name);
        Assert.Single(result.Sections);
        Assert.Equal("Main", result.Sections[0].Name);
        Assert.Equal(1, result.Sections[0].PriorityNumber);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task UpdateMenuAsync_WhenOwnerDoesNotMatch_ThrowsForbiddenException()
    {
        var menu = CreateMenu(Guid.NewGuid());
        var service = CreateService();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);

        var action = () => service.UpdateMenuAsync(menu.Id, new UpdateMenuDto { Name = "Dinner" }, Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenException>(action);
    }

    [Fact]
    public async Task CreateMenuSectionAsync_WhenNameAlreadyExists_ThrowsBadRequestException()
    {
        var ownerId = Guid.NewGuid();
        var section = new MenuSection(Guid.NewGuid(), "Main", 1);
        var menu = CreateMenu(ownerId, sections: [section]);
        var service = CreateService();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);

        var action = () => service.CreateMenuSectionAsync(menu.Id, new CreateMenuSectionDto { Name = "main" }, ownerId);

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task ReorderMenuSectionsAsync_WhenSectionSetIsPartial_ThrowsBadRequestException()
    {
        var ownerId = Guid.NewGuid();
        var firstSection = new MenuSection(Guid.NewGuid(), "Main", 1);
        var secondSection = new MenuSection(Guid.NewGuid(), "Desserts", 2);
        var menu = CreateMenu(ownerId, sections: [firstSection, secondSection]);
        var service = CreateService();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);

        var action = () => service.ReorderMenuSectionsAsync(menu.Id, new ReorderSectionsDto { SectionIds = [firstSection.Id] }, ownerId);

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task SaveMenuItemsAsync_WhenPriceIsNegative_ThrowsBadRequestException()
    {
        var ownerId = Guid.NewGuid();
        var section = CreateSectionWithItems(ownerId);
        var service = CreateService();

        _menuRepository.GetSectionByIdAsync(section.Id).Returns(section);

        var action = () => service.SaveMenuItemsAsync(section.Id, new SaveMenuItemsDto
        {
            Items = [new SaveMenuItemRowDto { Name = "Soup", Price = -1 }],
        }, ownerId);

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task UploadDishImageAsync_WhenSuccessful_ReturnsAssignmentDto()
    {
        var ownerId = Guid.NewGuid();
        var menu = CreateMenuWithOneItem(ownerId);
        var item = menu.Sections[0].Items[0];
        var service = CreateService();
        var file = CreateFormFile();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);
        _imageStorageService.SaveDishImageAsync(file, menu.Id).Returns("/images/dish-uploads/menu/photo.jpg");
        _dishImageRepository.AddAsync(Arg.Any<DishImage>()).Returns(call => call.Arg<DishImage>());
        _dishImageAssignmentRepository.GetNextOrderAsync(item.Id).Returns(1);
        _dishImageAssignmentRepository.AddAsync(Arg.Any<DishImageAssignment>()).Returns(call => call.Arg<DishImageAssignment>());

        var result = await service.UploadDishImageAsync(menu.Id, item.Id, file, ownerId);

        Assert.Equal(item.Id, result.MenuItemId);
        Assert.Equal(item.Name, result.MenuItemName);
        Assert.Equal(1, result.Order);
        Assert.Equal("/images/dish-uploads/menu/photo.jpg", result.DishImage.Url);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task RemoveDishImageAsync_WhenOwnerDoesNotMatch_ThrowsForbiddenException()
    {
        var menu = CreateMenu(Guid.NewGuid());
        var service = CreateService();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);

        var action = () => service.RemoveDishImageAsync(menu.Id, Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenException>(action);
    }

    [Fact]
    public async Task RemoveDishImageAsync_WhenImageIsOnlyAssignment_DeletesAssignmentImageAndFile()
    {
        var ownerId = Guid.NewGuid();
        var menu = CreateMenuWithOneItem(ownerId);
        var item = menu.Sections[0].Items[0];
        var dishImage = new DishImage("/images/dish-uploads/menu/photo.jpg", "photo.jpg");
        var assignment = AttachDishImageAssignment(menu, item, dishImage, 1);
        var service = CreateService();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);
        _dishImageAssignmentRepository.GetByIdAsync(assignment.Id).Returns(assignment);
        _dishImageAssignmentRepository.CountByDishImageIdAsync(dishImage.Id).Returns(1);

        await service.RemoveDishImageAsync(menu.Id, assignment.Id, ownerId);

        await _dishImageAssignmentRepository.Received(1).DeleteAsync(assignment.Id);
        await _dishImageRepository.Received(1).DeleteAsync(dishImage.Id);
        await _imageStorageService.Received(1).DeleteAsync(dishImage.Url);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task RemoveDishImageAsync_WhenImageHasOtherAssignments_DeletesOnlyAssignment()
    {
        var ownerId = Guid.NewGuid();
        var menu = CreateMenuWithOneItem(ownerId);
        var item = menu.Sections[0].Items[0];
        var dishImage = new DishImage("/images/dish-uploads/menu/photo.jpg", "photo.jpg");
        var assignment = AttachDishImageAssignment(menu, item, dishImage, 1);
        var service = CreateService();

        _menuRepository.GetByIdAsync(menu.Id).Returns(menu);
        _dishImageAssignmentRepository.GetByIdAsync(assignment.Id).Returns(assignment);
        _dishImageAssignmentRepository.CountByDishImageIdAsync(dishImage.Id).Returns(2);

        await service.RemoveDishImageAsync(menu.Id, assignment.Id, ownerId);

        await _dishImageAssignmentRepository.Received(1).DeleteAsync(assignment.Id);
        await _dishImageRepository.DidNotReceive().DeleteAsync(dishImage.Id);
        await _imageStorageService.DidNotReceive().DeleteAsync(dishImage.Url);
    }

    [Fact]
    public async Task DeleteSectionAsync_WhenSectionIsMissing_ThrowsNotFoundException()
    {
        var service = CreateService();
        var sectionId = Guid.NewGuid();

        _menuRepository.GetSectionByIdAsync(sectionId).Returns((MenuSection?)null);

        var action = () => service.DeleteSectionAsync(sectionId, Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task DeleteSectionAsync_WhenOwnerDoesNotMatch_ThrowsForbiddenException()
    {
        var section = CreateSectionWithItems(Guid.NewGuid());
        var service = CreateService();

        _menuRepository.GetSectionByIdAsync(section.Id).Returns(section);

        var action = () => service.DeleteSectionAsync(section.Id, Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenException>(action);
    }

    [Fact]
    public async Task DeleteSectionAsync_WhenSuccessful_DeletesSection()
    {
        var ownerId = Guid.NewGuid();
        var section = CreateSectionWithItems(ownerId);
        var service = CreateService();

        _menuRepository.GetSectionByIdAsync(section.Id).Returns(section);

        await service.DeleteSectionAsync(section.Id, ownerId);

        await _menuRepository.Received(1).DeleteSectionAsync(section.Id);
        await _unitOfWork.Received(1).CommitAsync();
    }

    private MenuService CreateService()
    {
        return new MenuService(_unitOfWork, _imageStorageService);
    }

    private static Restaurant CreateRestaurant(Guid ownerId)
    {
        return new Restaurant(
            ownerId,
            "Crave Plan",
            "+381601234567",
            "Test restaurant",
            new Address("Street 1", "Belgrade", "11000"),
            null);
    }

    private static OwnerPlan CreateOwnerPlan(Guid ownerId, int maxMenusPerRestaurant)
    {
        return new OwnerPlan(
            ownerId,
            Guid.NewGuid(),
            DateTime.UtcNow,
            null,
            null,
            maxRestaurants: 3,
            maxMenusPerRestaurant,
            reservationEnabled: true,
            autoRenew: false,
            featuresSnapshot: new Dictionary<string, JsonElement>());
    }

    private static Menu CreateMenu(Guid ownerId, IReadOnlyList<MenuSection>? sections = null)
    {
        var restaurant = CreateRestaurant(ownerId);
        var menu = new Menu(restaurant.Id, "Lunch");
        SetPrivateProperty(menu, nameof(Menu.Restaurant), restaurant);

        if (sections is null)
        {
            return menu;
        }

        foreach (var section in sections)
        {
            AttachSection(menu, section);
        }

        return menu;
    }

    private static MenuSection CreateSectionWithItems(Guid ownerId)
    {
        var section = new MenuSection(Guid.NewGuid(), "Main", 1);
        var menu = CreateMenu(ownerId, sections: [section]);
        var item = new MenuItem(section.Id, "Burger", null, 10, true, [], [], [], null);
        AttachItem(section, item);
        SetPrivateProperty(section, nameof(MenuSection.Menu), menu);
        return section;
    }

    private static Menu CreateMenuWithOneItem(Guid ownerId)
    {
        var section = new MenuSection(Guid.NewGuid(), "Main", 1);
        var menu = CreateMenu(ownerId, sections: [section]);
        var item = new MenuItem(section.Id, "Burger", null, 10, true, [], [], [], null);
        AttachItem(section, item);
        return menu;
    }

    private static DishImageAssignment AttachDishImageAssignment(Menu menu, MenuItem item, DishImage dishImage, int order)
    {
        var assignment = new DishImageAssignment(menu.Id, item.Id, dishImage.Id, order);
        SetPrivateProperty(assignment, nameof(DishImageAssignment.Menu), menu);
        SetPrivateProperty(assignment, nameof(DishImageAssignment.MenuItem), item);
        SetPrivateProperty(assignment, nameof(DishImageAssignment.DishImage), dishImage);

        var assignments = GetFieldValue<List<DishImageAssignment>>(dishImage, "_assignments");
        assignments.Add(assignment);

        var menuAssignments = GetFieldValue<List<DishImageAssignment>>(menu, "_dishImageAssignments");
        menuAssignments.Add(assignment);

        return assignment;
    }

    private static void AttachSection(Menu menu, MenuSection section)
    {
        SetPrivateProperty(section, nameof(MenuSection.Menu), menu);
        var sections = GetFieldValue<List<MenuSection>>(menu, "_sections");
        sections.Add(section);
    }

    private static void AttachItem(MenuSection section, MenuItem item)
    {
        SetPrivateProperty(item, nameof(MenuItem.MenuSection), section);
        var items = GetFieldValue<List<MenuItem>>(section, "_items");
        items.Add(item);
    }

    private static IFormFile CreateFormFile()
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes("image-content");
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, stream.Length, "file", "photo.jpg")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg",
        };
    }

    private static TField GetFieldValue<TField>(object target, string fieldName)
    {
        return (TField)target.GetType()
            .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(target)!;
    }

    private static void SetPrivateProperty<TTarget, TValue>(TTarget target, string propertyName, TValue value)
    {
        typeof(TTarget)
            .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(target, value);
    }
}