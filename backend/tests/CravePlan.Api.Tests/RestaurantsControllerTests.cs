using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.ComponentModel.DataAnnotations;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class RestaurantsControllerTests
{
    [Fact]
    public async Task GetPublicList_AllowsAnonymousAccess()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        restaurantService.GetPublicListAsync(1, 20).Returns([]);
        var ownerService = Substitute.For<IOwnerService>();

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/restaurants");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Owner_CanCreateRestaurant()
    {
        var ownerId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var createdRestaurant = new RestaurantDetailDto
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { City = "Belgrade", StreetAndNumber = "Street 1", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
        };

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.CreateAsync(ownerId, Arg.Any<CreateRestaurantDto>()).Returns(createdRestaurant);

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync("/api/restaurants", new CreateRestaurantDto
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
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithMissingRequiredFields_ReturnsUnprocessableEntity()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = Guid.NewGuid(), UserId = "owner-user" });

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync("/api/restaurants", new
        {
            name = "",
            phoneNumber = "",
            description = "",
            address = new
            {
                streetAndNumber = "Street 1",
                city = "Belgrade",
                postalCode = "11000",
                formattedAddress = "Street 1, Belgrade",
            },
        });

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
    }

    [Fact]
    public async Task GetMine_ReturnsTagsInPayload()
    {
        var ownerId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByOwnerIdAsync(ownerId).Returns([
            new RestaurantDetailDto
            {
                Id = Guid.NewGuid(),
                OwnerId = ownerId,
                Name = "Crave Plan",
                PhoneNumber = "+381601234567",
                Description = "Test restaurant",
                Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
                Tags = [new RestaurantTagDto { TagId = Guid.NewGuid(), TagName = "Italian", TagTypeId = Guid.NewGuid(), TagTypeName = "Cuisine" }],
            },
        ]);

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.GetAsync("/api/restaurants/mine");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<RestaurantDetailDto[]>();
        Assert.NotNull(payload);
        Assert.Single(payload!);
        Assert.Single(payload[0].Tags);
        Assert.Equal("Italian", payload[0].Tags[0].TagName);
    }

    [Fact]
    public async Task Update_WithTags_ReturnsUpdatedTagPayload()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            IsPublished = true,
        });
        restaurantService.UpdateAsync(restaurantId, Arg.Any<UpdateRestaurantDto>()).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            Tags = [new RestaurantTagDto { TagId = Guid.NewGuid(), TagName = "Italian", TagTypeId = Guid.NewGuid(), TagTypeName = "Cuisine" }],
            IsPublished = true,
        });

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PutAsJsonAsync($"/api/restaurants/{restaurantId}", new UpdateRestaurantDto
        {
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            TagIds = [Guid.NewGuid()],
            CustomTags = [],
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<RestaurantDetailDto>();
        Assert.NotNull(payload);
        Assert.Single(payload!.Tags);
    }

    [Fact]
    public async Task Update_WithEmptyTags_ReturnsEmptyTags()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            IsPublished = true,
        });
        restaurantService.UpdateAsync(restaurantId, Arg.Any<UpdateRestaurantDto>()).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            Tags = [],
            IsPublished = true,
        });

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PutAsJsonAsync($"/api/restaurants/{restaurantId}", new UpdateRestaurantDto
        {
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            TagIds = [],
            CustomTags = [],
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<RestaurantDetailDto>();
        Assert.NotNull(payload);
        Assert.Empty(payload!.Tags);
    }

    [Fact]
    public async Task UploadImage_WithValidJpeg_ReturnsOk()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.AddImageAsync(restaurantId, Arg.Any<IFormFile>(), "owner-user")
            .Returns("/images/restaurant-uploads/test/photo.jpg");

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsync($"/api/restaurants/{restaurantId}/images", CreateMultipartContent("photo.jpg"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UploadImage_WithDisallowedExtension_ReturnsBadRequest()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.AddImageAsync(restaurantId, Arg.Any<IFormFile>(), "owner-user")
            .Returns(_ => Task.FromException<string>(new ValidationException("Only .jpg, .jpeg, .png, and .webp files are allowed.")));

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsync($"/api/restaurants/{restaurantId}/images", CreateMultipartContent("photo.bmp"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadImage_WithLargeFile_ReturnsBadRequest()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.AddImageAsync(restaurantId, Arg.Any<IFormFile>(), "owner-user")
            .Returns(_ => Task.FromException<string>(new ValidationException("Image files must be 5 MB or smaller.")));

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsync($"/api/restaurants/{restaurantId}/images", CreateMultipartContent("photo.jpg", new byte[5_242_881]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadImage_ForNonOwnerRole_ReturnsForbidden()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Customer");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "customer-user");

        var response = await client.PostAsync($"/api/restaurants/{Guid.NewGuid()}/images", CreateMultipartContent("photo.jpg"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UploadImage_WhenRestaurantMissing_ReturnsNotFound()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.AddImageAsync(restaurantId, Arg.Any<IFormFile>(), "owner-user")
            .Returns(_ => Task.FromException<string>(new NotFoundException("Restaurant missing.")));

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsync($"/api/restaurants/{restaurantId}/images", CreateMultipartContent("photo.jpg"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteImage_WithValidPayload_ReturnsNoContent()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.RemoveImageAsync(restaurantId, "/images/restaurant-uploads/test/photo.jpg", "owner-user")
            .Returns(Task.CompletedTask);

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/restaurants/{restaurantId}/images")
        {
            Content = JsonContent.Create(new RemoveImageDto { ImageUrl = "/images/restaurant-uploads/test/photo.jpg" }),
        };

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeleteImage_WithMissingImageUrl_ReturnsUnprocessableEntity()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/restaurants/{Guid.NewGuid()}/images")
        {
            Content = JsonContent.Create(new RemoveImageDto { ImageUrl = string.Empty }),
        };

        var response = await client.SendAsync(request);

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
    }

    [Fact]
    public async Task DeleteImage_WhenImageMissing_ReturnsNotFound()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.RemoveImageAsync(restaurantId, "/images/restaurant-uploads/test/missing.jpg", "owner-user")
            .Returns(_ => Task.FromException(new NotFoundException("Image missing.")));

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/restaurants/{restaurantId}/images")
        {
            Content = JsonContent.Create(new RemoveImageDto { ImageUrl = "/images/restaurant-uploads/test/missing.jpg" }),
        };

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteImage_WhenDeletedThumbnail_SubsequentGetReturnsNullThumbnail()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var restaurantId = Guid.NewGuid();

        restaurantService.RemoveImageAsync(restaurantId, "/images/restaurant-uploads/test/thumb.jpg", "owner-user")
            .Returns(Task.CompletedTask);

        restaurantService.GetByIdAsync(restaurantId).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = Guid.NewGuid(),
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
            Thumbnail = null,
            IsPublished = true,
        });

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/restaurants/{restaurantId}/images")
        {
            Content = JsonContent.Create(new RemoveImageDto { ImageUrl = "/images/restaurant-uploads/test/thumb.jpg" }),
        };

        var deleteResponse = await client.SendAsync(deleteRequest);
        var getResponse = await client.GetAsync($"/api/restaurants/{restaurantId}");
        var payload = await getResponse.Content.ReadFromJsonAsync<RestaurantDetailDto>();

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.NotNull(payload);
        Assert.Null(payload!.Thumbnail);
    }

    [Fact]
    public async Task Create_WhenPlanLimitReached_ReturnsUnprocessableEntity()
    {
        var ownerId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.CreateAsync(ownerId, Arg.Any<CreateRestaurantDto>())
            .Returns(_ => Task.FromException<RestaurantDetailDto>(new BusinessRuleViolationException("Restaurant limit reached for current plan. Upgrade to add more restaurants.")));

        await using var factory = CreateFactory(restaurantService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync("/api/restaurants", new CreateRestaurantDto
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
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(IRestaurantService restaurantService, IOwnerService ownerService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IRestaurantService>();
            services.RemoveAll<IOwnerService>();
            services.RemoveAll<ITableService>();
            services.RemoveAll<IWorkScheduleService>();
            services.AddSingleton(restaurantService);
            services.AddSingleton(ownerService);
            services.AddSingleton(Substitute.For<ITableService>());
            services.AddSingleton(Substitute.For<IWorkScheduleService>());
            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            });
        });
    }

    private static MultipartFormDataContent CreateMultipartContent(string fileName, byte[]? bytes = null)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes ?? [1, 2, 3, 4]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "file", fileName);
        return content;
    }
}