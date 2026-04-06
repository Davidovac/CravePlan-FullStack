using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.DTOs.WorkSchedules;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class WorkScheduleControllerTests
{
    [Fact]
    public async Task GetSchedule_WhenOwnerCanManageRestaurant_ReturnsOk()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var workScheduleService = Substitute.For<IWorkScheduleService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
        });
        workScheduleService.GetByRestaurantIdAsync(restaurantId).Returns(new WorkScheduleDto
        {
            Id = Guid.NewGuid(),
            RestaurantId = restaurantId,
            Announcement = "Open late this weekend.",
            Entries = [],
        });

        await using var factory = CreateFactory(restaurantService, ownerService, workScheduleService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.GetAsync($"/api/restaurants/{restaurantId}/schedule");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateSchedule_WhenServiceRejectsPayload_ReturnsBadRequest()
    {
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var workScheduleService = Substitute.For<IWorkScheduleService>();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        restaurantService.GetByIdAsync(restaurantId).Returns(new RestaurantDetailDto
        {
            Id = restaurantId,
            OwnerId = ownerId,
            Name = "Crave Plan",
            PhoneNumber = "+381601234567",
            Description = "Test restaurant",
            Address = new AddressDto { StreetAndNumber = "Street 1", City = "Belgrade", PostalCode = "11000", FormattedAddress = "Street 1, Belgrade" },
        });
        workScheduleService.UpdateAsync(restaurantId, Arg.Any<UpdateWorkScheduleDto>())
            .Returns(_ => Task.FromException<WorkScheduleDto?>(new BadRequestException("Close Time must be after Open Time.")));

        await using var factory = CreateFactory(restaurantService, ownerService, workScheduleService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PutAsJsonAsync($"/api/restaurants/{restaurantId}/schedule", new UpdateWorkScheduleDto
        {
            Announcement = "Holiday hours",
            Entries = [],
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateSchedule_ForNonOwnerRole_ReturnsForbidden()
    {
        var restaurantService = Substitute.For<IRestaurantService>();
        var ownerService = Substitute.For<IOwnerService>();
        var workScheduleService = Substitute.For<IWorkScheduleService>();

        await using var factory = CreateFactory(restaurantService, ownerService, workScheduleService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Customer");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "customer-user");

        var response = await client.PutAsJsonAsync($"/api/restaurants/{Guid.NewGuid()}/schedule", new UpdateWorkScheduleDto());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(
        IRestaurantService restaurantService,
        IOwnerService ownerService,
        IWorkScheduleService workScheduleService)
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
            services.AddSingleton(workScheduleService);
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