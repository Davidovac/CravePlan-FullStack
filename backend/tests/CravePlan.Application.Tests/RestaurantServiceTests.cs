using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;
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
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class RestaurantServiceTests
{
    private readonly IImageStorageService _imageStorage = Substitute.For<IImageStorageService>();
    private readonly IMapper _mapper = CreateMapper();
    private readonly IOwnerPlanService _ownerPlanService = Substitute.For<IOwnerPlanService>();
    private readonly IOwnerService _ownerService = Substitute.For<IOwnerService>();
    private readonly IRestaurantRepository _restaurantRepository = Substitute.For<IRestaurantRepository>();
    private readonly ITagRepository _tagRepository = Substitute.For<ITagRepository>();
    private readonly ITagTypeRepository _tagTypeRepository = Substitute.For<ITagTypeRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public RestaurantServiceTests()
    {
        _unitOfWork.Restaurants.Returns(_restaurantRepository);
        _unitOfWork.Tags.Returns(_tagRepository);
        _unitOfWork.TagTypes.Returns(_tagTypeRepository);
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

    [Fact]
    public async Task UpdateAsync_WhenTagIdsProvided_SetsStandardTags()
    {
        var restaurant = CreateRestaurant();
        var service = CreateService();
        var tagType = new TagType("Cuisine");
        var tag = new Tag(tagType.Id, "Italian", "italian", null);
        var hydratedRestaurant = CreateRestaurant();
        SetPrivateProperty(hydratedRestaurant, nameof(Restaurant.Id), restaurant.Id);
        SetPrivateProperty(hydratedRestaurant, nameof(Restaurant.OwnerId), restaurant.OwnerId);
        SetPrivateProperty(tag, nameof(Tag.TagType), tagType);
        var hydratedRestaurantTag = RestaurantTag.Standard(restaurant.Id, tag.Id);
        SetPrivateProperty(hydratedRestaurantTag, nameof(RestaurantTag.Tag), tag);
        hydratedRestaurant.SetTags([hydratedRestaurantTag]);

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(
            Task.FromResult<Restaurant?>(restaurant),
            Task.FromResult<Restaurant?>(hydratedRestaurant));
        _tagRepository.GetAllAsync().Returns([tag]);
        _tagTypeRepository.GetAllAsync().Returns([]);

        var result = await service.UpdateAsync(restaurant.Id, CreateUpdateDto(tagIds: [tag.Id]));

        Assert.NotNull(result);
        Assert.Single(restaurant.RestaurantTags);
        Assert.Equal(tag.Id, restaurant.RestaurantTags[0].TagId);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task UpdateAsync_WhenTagsAreEmpty_ClearsExistingTags()
    {
        var restaurant = CreateRestaurant();
        restaurant.SetTags([RestaurantTag.Standard(restaurant.Id, Guid.NewGuid())]);
        var service = CreateService();

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _tagRepository.GetAllAsync().Returns([]);
        _tagTypeRepository.GetAllAsync().Returns([]);

        await service.UpdateAsync(restaurant.Id, CreateUpdateDto());

        Assert.Empty(restaurant.RestaurantTags);
    }

    [Fact]
    public async Task UpdateAsync_WhenTagDoesNotExist_ThrowsNotFoundException()
    {
        var restaurant = CreateRestaurant();
        var service = CreateService();

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _tagRepository.GetAllAsync().Returns([]);
        _tagTypeRepository.GetAllAsync().Returns([]);

        var action = () => service.UpdateAsync(restaurant.Id, CreateUpdateDto(tagIds: [Guid.NewGuid()]));

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task AddImageAsync_WhenStorageRejectsFile_ThrowsValidationException()
    {
        var restaurant = CreateRestaurant();
        var service = CreateService();
        var file = CreateFormFile("photo.bmp");

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = restaurant.OwnerId, UserId = "owner-user" });
        _imageStorage.SaveAsync(Arg.Any<IFormFile>(), restaurant.Id)
            .Returns(_ => Task.FromException<string>(new ValidationException("Only .jpg, .jpeg, .png, and .webp files are allowed.")));

        var action = () => service.AddImageAsync(restaurant.Id, file, "owner-user");

        await Assert.ThrowsAsync<ValidationException>(action);
    }

    [Fact]
    public async Task AddImageAsync_WhenImageSaved_AppendsUrlAndCommits()
    {
        var restaurant = CreateRestaurant();
        var service = CreateService();
        var file = CreateFormFile("photo.jpg");
        const string imageUrl = "/images/restaurant-uploads/test/photo.jpg";

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = restaurant.OwnerId, UserId = "owner-user" });
        _imageStorage.SaveAsync(Arg.Any<IFormFile>(), restaurant.Id).Returns(imageUrl);

        var result = await service.AddImageAsync(restaurant.Id, file, "owner-user");

        Assert.Equal(imageUrl, result);
        Assert.Contains(imageUrl, restaurant.Images);
        await _imageStorage.Received(1).SaveAsync(Arg.Any<IFormFile>(), restaurant.Id);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task RemoveImageAsync_WhenImageMissing_ThrowsNotFoundException()
    {
        var restaurant = CreateRestaurant(images: []);
        var service = CreateService();

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = restaurant.OwnerId, UserId = "owner-user" });

        var action = () => service.RemoveImageAsync(restaurant.Id, "/images/restaurant-uploads/test/missing.jpg", "owner-user");

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task RemoveImageAsync_WhenImageExists_RemovesImageAndClearsThumbnail()
    {
        const string retainedImage = "/images/restaurant-uploads/test/retained.jpg";
        const string deletedImage = "/images/restaurant-uploads/test/deleted.jpg";
        var restaurant = CreateRestaurant(images: [deletedImage, retainedImage], thumbnail: deletedImage);
        var service = CreateService();

        _restaurantRepository.GetByIdAsync(restaurant.Id).Returns(restaurant);
        _ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = restaurant.OwnerId, UserId = "owner-user" });

        await service.RemoveImageAsync(restaurant.Id, deletedImage, "owner-user");

        Assert.DoesNotContain(deletedImage, restaurant.Images);
        Assert.Contains(retainedImage, restaurant.Images);
        Assert.Null(restaurant.Thumbnail);
        await _imageStorage.Received(1).DeleteAsync(deletedImage);
        await _unitOfWork.Received(1).CommitAsync();
    }

    private RestaurantService CreateService()
    {
        return new RestaurantService(_unitOfWork, _ownerService, _ownerPlanService, _imageStorage, _mapper);
    }

    private static Restaurant CreateRestaurant(IEnumerable<string>? images = null, string? thumbnail = null)
    {
        return new Restaurant(
            Guid.NewGuid(),
            "Crave Plan",
            "+381601234567",
            "Test restaurant",
            new Address("Street 1", "Belgrade", "11000", "Street 1, Belgrade"),
            null,
            images: images,
            thumbnail: thumbnail);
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

    private static UpdateRestaurantDto CreateUpdateDto(IReadOnlyList<Guid>? tagIds = null, IReadOnlyList<UpdateCustomTagDto>? customTags = null)
    {
        return new UpdateRestaurantDto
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
            TagIds = tagIds ?? [],
            CustomTags = customTags ?? [],
        };
    }

    private static IFormFile CreateFormFile(string fileName, byte[]? bytes = null)
    {
        var content = bytes ?? Encoding.UTF8.GetBytes("image-content");
        var stream = new MemoryStream(content);

        return new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg",
        };
    }

    private static void SetPrivateProperty<TTarget, TValue>(TTarget target, string propertyName, TValue value)
    {
        typeof(TTarget)
            .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(target, value);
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