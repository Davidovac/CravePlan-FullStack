using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.DTOs.Tables;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class TablesControllerTests
{
    [Fact]
    public async Task GetTables_WhenOwnerCanManageRestaurant_ReturnsOkWithPayload()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var tableService = Substitute.For<ITableService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(CreateRestaurant(restaurantId, ownerId));
        tableService.GetByRestaurantIdAsync(restaurantId).Returns([
            new TableDto
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurantId,
                Code = "2-01",
                MaxGuests = 6,
                MinGuests = 5,
                PlacedAt = 2,
                SmokingArea = false,
                ReservableFrom = null,
                ReservableTo = null,
            },
        ]);

        await using var factory = CreateFactory(restaurantService, ownerService, tableService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.GetAsync($"/api/restaurants/{restaurantId}/tables");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TableDto[]>();
        Assert.NotNull(payload);
        Assert.Single(payload!);
        Assert.Equal("2-01", payload[0].Code);
    }

    [Fact]
    public async Task GetTables_ForNonOwnerRole_ReturnsForbidden()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var tableService = Substitute.For<ITableService>();

        await using var factory = CreateFactory(restaurantService, ownerService, tableService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Customer");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "customer-user");

        var response = await client.GetAsync($"/api/restaurants/{Guid.NewGuid()}/tables");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task SaveTables_WhenServiceRejectsPayload_ReturnsBadRequest()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var tableService = Substitute.For<ITableService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(CreateRestaurant(restaurantId, ownerId));
        tableService.SaveBatchAsync(restaurantId, Arg.Any<UpdateTableBatchDto>())
            .Returns(_ => Task.FromException<IReadOnlyList<TableDto>>(new BadRequestException("ReservableFrom must be before ReservableTo.")));

        await using var factory = CreateFactory(restaurantService, ownerService, tableService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PutAsJsonAsync($"/api/restaurants/{restaurantId}/tables", new UpdateTableBatchDto
        {
            TableCount = 2,
            PlacedAt = 2,
            MaxGuests = 4,
            MinGuests = null,
            SmokingArea = false,
            IsRegularTimes = false,
            ReservableFrom = new TimeOnly(22, 0),
            ReservableTo = new TimeOnly(18, 0),
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveTables_EditReconcile_ReturnsOkWithUpdatedList()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var tableId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var tableService = Substitute.For<ITableService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(CreateRestaurant(restaurantId, ownerId));
        tableService.SaveBatchAsync(restaurantId, Arg.Any<UpdateTableBatchDto>()).Returns([
            new TableDto
            {
                Id = tableId,
                RestaurantId = restaurantId,
                Code = "2-01",
                MaxGuests = 6,
                MinGuests = 5,
                PlacedAt = 2,
                SmokingArea = true,
                ReservableFrom = "16:00:00",
                ReservableTo = "22:00:00",
            },
        ]);

        await using var factory = CreateFactory(restaurantService, ownerService, tableService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PutAsJsonAsync($"/api/restaurants/{restaurantId}/tables", new UpdateTableBatchDto
        {
            BatchIds = [tableId],
            TableCount = 1,
            PlacedAt = 2,
            MaxGuests = 6,
            MinGuests = 5,
            SmokingArea = true,
            IsRegularTimes = false,
            ReservableFrom = new TimeOnly(16, 0),
            ReservableTo = new TimeOnly(22, 0),
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TableDto[]>();
        Assert.NotNull(payload);
        Assert.Single(payload!);
        Assert.Equal("2-01", payload[0].Code);
    }

    private static RestaurantDetailDto CreateRestaurant(Guid restaurantId, Guid ownerId)
    {
        return new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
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
        };
    }

    private static TestWebApplicationFactory CreateFactory(
        IRestaurantService restaurantService,
        IOwnerService ownerService,
        ITableService tableService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IRestaurantService>();
            services.RemoveAll<IOwnerService>();
            services.RemoveAll<ITableService>();
            services.AddSingleton(restaurantService);
            services.AddSingleton(ownerService);
            services.AddSingleton(tableService);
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