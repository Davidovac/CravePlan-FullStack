using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.OwnerPanel;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class OwnerPanelControllerTests
{
    [Fact]
    public async Task Owner_CanGetPanelStatus_WhenNoActivePlanExists()
    {
        var ownerPanelService = Substitute.For<IOwnerPanelService>();
        ownerPanelService.GetStatusAsync("owner-user").Returns(new OwnerPanelStatusDto
        {
            HasActivePlan = false,
            ActivePlan = null,
        });

        await using var factory = CreateFactory(ownerPanelService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.GetAsync("/api/owner/panel");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<OwnerPanelStatusDto>();
        Assert.NotNull(payload);
        Assert.False(payload!.HasActivePlan);
    }

    [Fact]
    public async Task Owner_CanSubscribeToPlan()
    {
        var ownerPanelService = Substitute.For<IOwnerPanelService>();
        var planId = Guid.NewGuid();
        var result = new ActiveOwnerPlanSummaryDto
        {
            Id = Guid.NewGuid(),
            PlanId = planId,
            PlanName = "Origin",
            Status = "Trial",
            TrialEndsAt = DateTime.UtcNow.AddDays(7),
            StartedAt = DateTime.UtcNow,
            MaxRestaurants = 1,
            MaxMenusPerRestaurant = 2,
        };
        ownerPanelService.SubscribeAsync("owner-user", Arg.Any<SubscribeToPlanDto>()).Returns(result);

        await using var factory = CreateFactory(ownerPanelService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync("/api/owner/panel/subscribe", new SubscribeToPlanDto { PlanId = result.PlanId });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<ActiveOwnerPlanSummaryDto>();
        Assert.NotNull(payload);
        Assert.Equal(planId, payload!.PlanId);
        Assert.Equal("Origin", payload.PlanName);
        Assert.Equal("Trial", payload!.Status);
    }

    [Fact]
    public async Task Owner_SubscribeReturnsConflict_WhenServiceRejectsDuplicateSubscription()
    {
        var ownerPanelService = Substitute.For<IOwnerPanelService>();
        ownerPanelService.SubscribeAsync("owner-user", Arg.Any<SubscribeToPlanDto>())
            .Returns(_ => Task.FromException<ActiveOwnerPlanSummaryDto>(new ConflictException("Owner already has an active subscription.")));

        await using var factory = CreateFactory(ownerPanelService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync("/api/owner/panel/subscribe", new SubscribeToPlanDto { PlanId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Owner_SubscribeReturnsNotFound_WhenPlanDoesNotExist()
    {
        var ownerPanelService = Substitute.For<IOwnerPanelService>();
        ownerPanelService.SubscribeAsync("owner-user", Arg.Any<SubscribeToPlanDto>())
            .Returns(_ => Task.FromException<ActiveOwnerPlanSummaryDto>(new NotFoundException("Plan not found.")));

        await using var factory = CreateFactory(ownerPanelService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.PostAsJsonAsync("/api/owner/panel/subscribe", new SubscribeToPlanDto { PlanId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unauthenticated_User_CannotAccessOwnerPanel()
    {
        var ownerPanelService = Substitute.For<IOwnerPanelService>();

        await using var factory = CreateFactory(ownerPanelService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/owner/panel");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NonOwner_User_CannotAccessOwnerPanel()
    {
        var ownerPanelService = Substitute.For<IOwnerPanelService>();

        await using var factory = CreateFactory(ownerPanelService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "admin-user");

        var response = await client.GetAsync("/api/owner/panel");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(IOwnerPanelService ownerPanelService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IOwnerPanelService>();
            services.AddSingleton(ownerPanelService);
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