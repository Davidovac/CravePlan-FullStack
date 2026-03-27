using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class RestaurantServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly IOwnerPlanService _ownerPlanService = Substitute.For<IOwnerPlanService>();
    private readonly IOwnerService _ownerService = Substitute.For<IOwnerService>();
    private readonly IRestaurantRepository _restaurantRepository = Substitute.For<IRestaurantRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public RestaurantServiceTests()
    {
        _unitOfWork.Restaurants.Returns(_restaurantRepository);
    }

    [Fact]
    public async Task CreateAsync_WhenRestaurantLimitReached_ThrowsBusinessRuleViolationException()
    {
        var ownerId = Guid.NewGuid();
        var service = CreateService();
        _ownerService.GetByIdAsync(ownerId).Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        _ownerPlanService.GetActiveByOwnerIdAsync(ownerId).Returns(new OwnerPlanDto { OwnerId = ownerId, MaxRestaurants = 1 });
        _restaurantRepository.CountByOwnerIdAsync(ownerId).Returns(1);

        var action = () => service.CreateAsync(ownerId, CreateDto());

        await Assert.ThrowsAsync<BusinessRuleViolationException>(action);
    }

    [Fact]
    public async Task CreateAsync_WhenRestaurantCreated_SeedsWorkSchedule()
    {
        var ownerId = Guid.NewGuid();
        var service = CreateService();
        _ownerService.GetByIdAsync(ownerId).Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        _ownerPlanService.GetActiveByOwnerIdAsync(ownerId).Returns(new OwnerPlanDto { OwnerId = ownerId, MaxRestaurants = 3 });
        _restaurantRepository.CountByOwnerIdAsync(ownerId).Returns(0);
        _restaurantRepository.AddAsync(Arg.Any<Restaurant>()).Returns(call => call.Arg<Restaurant>());

        var result = await service.CreateAsync(ownerId, CreateDto());

        Assert.NotNull(result);
        Assert.NotNull(result.WorkSchedule);
        Assert.Equal(7, result.WorkSchedule!.Entries.Count);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task PublishAsync_WhenRestaurantExists_PublishesRestaurant()
    {
        var restaurant = new Restaurant(Guid.NewGuid(), "Name", "123", "Desc", new Address("Street 1", "Belgrade", "11000", "Street 1, Belgrade"), null);
        var service = CreateService();
        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);

        var result = await service.PublishAsync(restaurant.Id);

        Assert.True(result);
        Assert.True(restaurant.IsPublished);
        await _restaurantRepository.Received(1).UpdateAsync(restaurant);
    }

    private RestaurantService CreateService()
    {
        return new RestaurantService(_unitOfWork, _ownerService, _ownerPlanService, _mapper);
    }

    private static CreateRestaurantDto CreateDto()
    {
        return new CreateRestaurantDto
        {
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto
            {
                StreetAndNumber = "Street 1",
                City = "Belgrade",
                PostalCode = "11000",
                FormattedAddress = "Street 1, Belgrade",
            },
            Coordinates = new CoordinatesDto
            {
                Latitude = 44.8176,
                Longitude = 20.4633,
            },
        };
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RestaurantMappingProfile>();
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}