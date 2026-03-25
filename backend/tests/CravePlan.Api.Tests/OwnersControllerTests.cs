using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class OwnersControllerTests
{
    [Fact]
    public async Task GetAll_WithoutAuthentication_ReturnsUnauthorized()
    {
        var ownerService = Substitute.For<IOwnerService>();

        await using var factory = CreateFactory(ownerService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/owners");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_WithOwnerRole_ReturnsForbidden()
    {
        var ownerService = Substitute.For<IOwnerService>();

        await using var factory = CreateFactory(ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Owner");

        var response = await client.GetAsync("/api/owners");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanExecuteOwnerCrudEndpoints()
    {
        var ownerService = Substitute.For<IOwnerService>();
        var owner = new OwnerDto
        {
            Id = Guid.NewGuid(),
            UserId = "owner-user",
            CreatedAt = DateTime.UtcNow,
        };

        ownerService.GetAllAsync().Returns([owner]);
        ownerService.GetByIdAsync(owner.Id).Returns(owner);
        ownerService.CreateAsync("owner-user").Returns((owner, null as CreateOwnerError?));
        ownerService.DeleteAsync(owner.Id).Returns(true);

        await using var factory = CreateFactory(ownerService);
        using var client = factory.CreateHttpsClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Administrator");

        var listResponse = await client.GetAsync("/api/owners");
        var getByIdResponse = await client.GetAsync($"/api/owners/{owner.Id}");
        var createResponse = await client.PostAsJsonAsync("/api/owners", new { userId = "owner-user" });
        var deleteResponse = await client.DeleteAsync($"/api/owners/{owner.Id}");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getByIdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(IOwnerService ownerService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<IOwnerService>();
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