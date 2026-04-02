using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Admin;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class AdminControllerTests
{
    [Fact]
    public async Task UsersEndpoint_WithoutAuthentication_ReturnsUnauthorized()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/admin/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanCreateInvitedUser()
    {
        var adminUserService = Substitute.For<IAdminUserService>();
        adminUserService.CreateInviteAsync(Arg.Any<CreateUserInviteDto>()).Returns(new UserDto
        {
            Id = "user-1",
            Email = "newuser@example.com",
            FirstName = "Jane",
            LastName = "Doe",
            Roles = ["Customer"],
        });

        await using var factory = CreateFactory(adminUserService: adminUserService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.PostAsJsonAsync("/api/admin/users", new
        {
            email = "newuser@example.com",
            firstName = "Jane",
            lastName = "Doe",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanListOwners()
    {
        var ownerId = Guid.NewGuid();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerPlanService = Substitute.For<IOwnerPlanService>();
        var userService = Substitute.For<IUserService>();

        ownerService.GetAllAsync().Returns([
            new OwnerDto { Id = ownerId, UserId = "owner-user", CreatedAt = DateTime.UtcNow },
        ]);
        userService.GetByIdAsync("owner-user").Returns(new UserAccountInfo
        {
            Id = "owner-user",
            Email = "owner@example.com",
            FirstName = "Owner",
            LastName = "User",
        });
        ownerPlanService.GetByOwnerIdAsync(ownerId).Returns([]);
        ownerPlanService.GetActiveByOwnerIdAsync(ownerId).Returns((Application.DTOs.OwnerPlans.OwnerPlanDto?)null);

        await using var factory = CreateFactory(ownerService: ownerService, ownerPlanService: ownerPlanService, userService: userService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.GetAsync("/api/admin/owners");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanListOwnersWithPlanNames()
    {
        var ownerId = Guid.NewGuid();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerPlanService = Substitute.For<IOwnerPlanService>();
        var userService = Substitute.For<IUserService>();
        var ownerPlanId = Guid.NewGuid();
        var planId = Guid.NewGuid();

        ownerService.GetAllAsync().Returns([
            new OwnerDto { Id = ownerId, UserId = "owner-user", CreatedAt = DateTime.UtcNow },
        ]);
        userService.GetByIdAsync("owner-user").Returns(new UserAccountInfo
        {
            Id = "owner-user",
            Email = "owner@example.com",
            FirstName = "Owner",
            LastName = "User",
        });
        ownerPlanService.GetByOwnerIdAsync(ownerId).Returns([
            new Application.DTOs.OwnerPlans.OwnerPlanDto
            {
                Id = ownerPlanId,
                OwnerId = ownerId,
                PlanId = planId,
                PlanName = "Professional",
                CreatedAt = DateTime.UtcNow,
                StartedAt = DateTime.UtcNow,
                FeaturesSnapshot = [],
                FeaturesOverrides = [],
            },
        ]);
        ownerPlanService.GetActiveByOwnerIdAsync(ownerId).Returns(new Application.DTOs.OwnerPlans.OwnerPlanDto
        {
            Id = ownerPlanId,
            OwnerId = ownerId,
            PlanId = planId,
            PlanName = "Professional",
            CreatedAt = DateTime.UtcNow,
            StartedAt = DateTime.UtcNow,
            FeaturesSnapshot = [],
            FeaturesOverrides = [],
        });

        await using var factory = CreateFactory(ownerService: ownerService, ownerPlanService: ownerPlanService, userService: userService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.GetAsync("/api/admin/owners");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var results = await response.Content.ReadFromJsonAsync<List<AdminOwnerDto>>();
        Assert.NotNull(results);
        Assert.Single(results);
        Assert.Equal("Professional", results[0].ActivePlan?.PlanName);
        Assert.Equal("Professional", results[0].PlanHistory[0].PlanName);
    }

    [Fact]
    public async Task Administrator_CanUpdateUserPhoneNumber()
    {
        var adminUserService = Substitute.For<IAdminUserService>();
        adminUserService.UpdateAsync("user-1", Arg.Any<UpdateUserDto>()).Returns(new UserDto
        {
            Id = "user-1",
            Email = "user@example.com",
            PhoneNumber = "+38164123456",
            FirstName = "Jane",
            LastName = "Doe",
            Roles = ["Customer"],
        });

        await using var factory = CreateFactory(adminUserService: adminUserService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.PutAsJsonAsync("/api/admin/users/user-1", new
        {
            email = "user@example.com",
            phoneNumber = "+38164123456",
            firstName = "Jane",
            lastName = "Doe",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(result);
        Assert.Equal("+38164123456", result.PhoneNumber);
    }

    [Fact]
    public async Task Administrator_CanActivateUser()
    {
        var adminUserService = Substitute.For<IAdminUserService>();
        adminUserService.ActivateAsync("user-1").Returns(Task.CompletedTask);

        await using var factory = CreateFactory(adminUserService: adminUserService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.PostAsync("/api/admin/users/user-1/activate", content: null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanDemoteOwner()
    {
        var adminUserService = Substitute.For<IAdminUserService>();
        adminUserService.DemoteToUserAsync("user-1").Returns(Task.CompletedTask);

        await using var factory = CreateFactory(adminUserService: adminUserService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.PostAsync("/api/admin/users/user-1/demote", content: null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ActivateUser_WhenAlreadyActive_ReturnsBadRequest()
    {
        var adminUserService = Substitute.For<IAdminUserService>();
        adminUserService.ActivateAsync("user-1").Returns(Task.FromException(new BadRequestException("User 'user-1' is already active.")));

        await using var factory = CreateFactory(adminUserService: adminUserService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var response = await client.PostAsync("/api/admin/users/user-1/activate", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(
        IAdminUserService? adminUserService = null,
        IOwnerService? ownerService = null,
        IOwnerPlanService? ownerPlanService = null,
        IUserService? userService = null)
    {
        adminUserService ??= Substitute.For<IAdminUserService>();
        ownerService ??= Substitute.For<IOwnerService>();
        ownerPlanService ??= Substitute.For<IOwnerPlanService>();
        userService ??= Substitute.For<IUserService>();

        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IAdminUserService>();
            services.RemoveAll<IOwnerService>();
            services.RemoveAll<IOwnerPlanService>();
            services.RemoveAll<IUserService>();
            services.AddSingleton(adminUserService);
            services.AddSingleton(ownerService);
            services.AddSingleton(ownerPlanService);
            services.AddSingleton(userService);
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