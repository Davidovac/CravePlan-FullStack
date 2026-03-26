using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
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
            services.AddSingleton(restaurantService);
            services.AddSingleton(ownerService);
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
}