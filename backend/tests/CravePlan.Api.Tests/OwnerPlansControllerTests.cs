using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class OwnerPlansControllerTests
{
    [Fact]
    public async Task Owner_CanAssignPlanToOwnAccount()
    {
        var ownerId = Guid.NewGuid();
        var ownerPlanService = Substitute.For<IOwnerPlanService>();
        var ownerService = Substitute.For<IOwnerService>();

        ownerService.GetByIdAsync(ownerId).Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        ownerPlanService.CreateAsync(ownerId, Arg.Any<AssignPlanDto>()).Returns(new OwnerPlanDto
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            PlanId = Guid.NewGuid(),
            StartedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            MaxRestaurants = 2,
            MaxMenusPerRestaurant = 3,
            ReservationEnabled = true,
            IsActive = true,
        });

        await using var factory = CreateFactory(ownerPlanService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync($"/api/owners/{ownerId}/plans", new { planId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_WhenServiceThrowsConflict_ReturnsConflictProblemDetails()
    {
        var ownerId = Guid.NewGuid();
        var ownerPlanService = Substitute.For<IOwnerPlanService>();
        var ownerService = Substitute.For<IOwnerService>();

        ownerService.GetByIdAsync(ownerId).Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        ownerPlanService.CreateAsync(ownerId, Arg.Any<AssignPlanDto>())
            .Returns(_ => Task.FromException<OwnerPlanDto>(new ConflictException("Owner already has an active plan.")));

        await using var factory = CreateFactory(ownerPlanService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync($"/api/owners/{ownerId}/plans", new { planId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(IOwnerPlanService ownerPlanService, IOwnerService ownerService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IOwnerPlanService>();
            services.RemoveAll<IOwnerService>();
            services.AddSingleton(ownerPlanService);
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