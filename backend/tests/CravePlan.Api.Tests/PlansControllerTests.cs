using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Plans;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class PlansControllerTests
{
    [Fact]
    public async Task Administrator_CanExecutePlanCrudEndpoints()
    {
        var planService = Substitute.For<IPlanService>();
        var plan = new PlanDto
        {
            Id = Guid.NewGuid(),
            Name = "Pro",
            Description = "Plan",
            MaxRestaurants = 3,
            MaxMenusPerRestaurant = 4,
            Price = 2999,
            ReservationEnabled = true,
            TrialDays = 14,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        planService.GetAllAsync().Returns([plan]);
        planService.GetByIdAsync(plan.Id).Returns(plan);
        planService.CreateAsync(Arg.Any<CreatePlanDto>()).Returns(plan);
        planService.UpdateAsync(plan.Id, Arg.Any<UpdatePlanDto>()).Returns(plan);
        planService.DeleteAsync(plan.Id).Returns(true);

        await using var factory = CreateFactory(planService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var listResponse = await client.GetAsync("/api/plans");
        var getByIdResponse = await client.GetAsync($"/api/plans/{plan.Id}");
        var createResponse = await client.PostAsJsonAsync("/api/plans", new CreatePlanDto
        {
            Name = "Pro",
            Description = "Plan",
            MaxRestaurants = 3,
            MaxMenusPerRestaurant = 4,
            Price = 2999,
        });
        var updateResponse = await client.PutAsJsonAsync($"/api/plans/{plan.Id}", new UpdatePlanDto
        {
            Name = "Pro Plus",
            Description = "Updated",
            MaxRestaurants = 4,
            MaxMenusPerRestaurant = 5,
            Price = 3999,
        });
        var deleteResponse = await client.DeleteAsync($"/api/plans/{plan.Id}");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getByIdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Owner_CannotMutatePlans()
    {
        var planService = Substitute.For<IPlanService>();

        await using var factory = CreateFactory(planService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");

        var response = await client.PostAsJsonAsync("/api/plans", new CreatePlanDto
        {
            Name = "Pro",
            Description = "Plan",
            MaxRestaurants = 3,
            MaxMenusPerRestaurant = 4,
            Price = 2999,
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_CanGetActivePlans()
    {
        var planService = Substitute.For<IPlanService>();
        planService.GetAllActiveAsync().Returns([
            new PlanDto
            {
                Id = Guid.NewGuid(),
                Name = "Origin",
                Description = "Starter",
                MaxRestaurants = 1,
                MaxMenusPerRestaurant = 2,
                Price = 3000,
                ReservationEnabled = true,
                TrialDays = 7,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            },
            new PlanDto
            {
                Id = Guid.NewGuid(),
                Name = "Rising Force",
                Description = "Growth",
                MaxRestaurants = 3,
                MaxMenusPerRestaurant = 3,
                Price = 6000,
                ReservationEnabled = true,
                TrialDays = 14,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            },
            new PlanDto
            {
                Id = Guid.NewGuid(),
                Name = "Empire Builder",
                Description = "Scale",
                MaxRestaurants = 7,
                MaxMenusPerRestaurant = 4,
                Price = 11000,
                ReservationEnabled = true,
                TrialDays = 30,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            },
        ]);

        await using var factory = CreateFactory(planService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/plans/active");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var plans = await response.Content.ReadFromJsonAsync<List<PlanDto>>();
        Assert.NotNull(plans);
        Assert.Equal(3, plans!.Count);
        Assert.Collection(plans!,
            plan =>
            {
                Assert.Equal("Origin", plan.Name);
                Assert.Equal(3000, plan.Price);
                Assert.Equal(7, plan.TrialDays);
                Assert.Equal(1, plan.MaxRestaurants);
                Assert.Equal(2, plan.MaxMenusPerRestaurant);
            },
            plan =>
            {
                Assert.Equal("Rising Force", plan.Name);
                Assert.Equal(6000, plan.Price);
                Assert.Equal(14, plan.TrialDays);
                Assert.Equal(3, plan.MaxRestaurants);
                Assert.Equal(3, plan.MaxMenusPerRestaurant);
            },
            plan =>
            {
                Assert.Equal("Empire Builder", plan.Name);
                Assert.Equal(11000, plan.Price);
                Assert.Equal(30, plan.TrialDays);
                Assert.Equal(7, plan.MaxRestaurants);
                Assert.Equal(4, plan.MaxMenusPerRestaurant);
            });
    }

    private static TestWebApplicationFactory CreateFactory(IPlanService planService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IPlanService>();
            services.AddSingleton(planService);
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