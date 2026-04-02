using System.Net;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class MenusControllerTests
{
    [Fact]
    public async Task Owner_CanDeleteDishImage()
    {
        var menuService = Substitute.For<IMenuService>();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerId = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var assignmentId = Guid.NewGuid();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });

        await using var factory = CreateFactory(menuService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.DeleteAsync($"/api/menus/{menuId}/dish-images/{assignmentId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await menuService.Received(1).RemoveDishImageAsync(menuId, assignmentId, ownerId);
    }

    [Fact]
    public async Task DeleteDishImage_WhenForbidden_ReturnsForbidden()
    {
        var menuService = Substitute.For<IMenuService>();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerId = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var assignmentId = Guid.NewGuid();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        menuService.RemoveDishImageAsync(menuId, assignmentId, ownerId)
            .Returns(Task.FromException(new ForbiddenException("You do not have access to manage this menu.")));

        await using var factory = CreateFactory(menuService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.DeleteAsync($"/api/menus/{menuId}/dish-images/{assignmentId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Owner_CanDeleteSection()
    {
        var menuService = Substitute.For<IMenuService>();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerId = Guid.NewGuid();
        var sectionId = Guid.NewGuid();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });

        await using var factory = CreateFactory(menuService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.DeleteAsync($"/api/menu-sections/{sectionId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await menuService.Received(1).DeleteSectionAsync(sectionId, ownerId);
    }

    [Fact]
    public async Task DeleteSection_WhenForbidden_ReturnsForbidden()
    {
        var menuService = Substitute.For<IMenuService>();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerId = Guid.NewGuid();
        var sectionId = Guid.NewGuid();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        menuService.DeleteSectionAsync(sectionId, ownerId)
            .Returns(Task.FromException(new ForbiddenException("You do not have access to manage this section.")));

        await using var factory = CreateFactory(menuService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.DeleteAsync($"/api/menu-sections/{sectionId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteSection_WhenMissing_ReturnsNotFound()
    {
        var menuService = Substitute.For<IMenuService>();
        var ownerService = Substitute.For<IOwnerService>();
        var ownerId = Guid.NewGuid();
        var sectionId = Guid.NewGuid();

        ownerService.GetByUserIdAsync("owner-user").Returns(new OwnerDto { Id = ownerId, UserId = "owner-user" });
        menuService.DeleteSectionAsync(sectionId, ownerId)
            .Returns(Task.FromException(new NotFoundException($"Section with id '{sectionId}' was not found.")));

        await using var factory = CreateFactory(menuService, ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "owner-user");

        var response = await client.DeleteAsync($"/api/menu-sections/{sectionId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(IMenuService menuService, IOwnerService ownerService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IMenuService>();
            services.RemoveAll<IOwnerService>();
            services.AddSingleton(menuService);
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