using System.Net;
using System.Net.Http.Json;
using CravePlan.Application.DTOs.Tags;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CravePlan.Api.Tests;

public sealed class TagsControllerTests
{
    [Fact]
    public async Task GetTagTypes_ReturnsAllTagTypes()
    {
        var tagService = Substitute.For<ITagService>();
        tagService.GetTagTypesAsync().Returns([
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Amenity" },
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Cuisine" },
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Descriptor" },
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Dietary" },
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Occasion" },
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Price Range" },
            new TagTypeDto { Id = Guid.NewGuid(), Name = "Custom" },
        ]);

        await using var factory = CreateFactory(tagService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/tag-types");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TagTypeDto[]>();
        Assert.NotNull(payload);
        Assert.Equal(7, payload!.Length);
    }

    [Fact]
    public async Task GetTagsByType_ReturnsFilteredTags()
    {
        var tagTypeId = Guid.NewGuid();
        var tagService = Substitute.For<ITagService>();
        tagService.GetTagsByTypeAsync(tagTypeId).Returns([
            new TagDto { Id = Guid.NewGuid(), TagTypeId = tagTypeId, TagTypeName = "Cuisine", Name = "Italian", Slug = "italian", IsActive = true, CreatedAt = DateTime.UtcNow },
        ]);

        await using var factory = CreateFactory(tagService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync($"/api/tags/by-type/{tagTypeId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TagDto[]>();
        Assert.NotNull(payload);
        Assert.Single(payload!);
        Assert.Equal("Italian", payload[0].Name);
    }

    [Fact]
    public async Task GetTagsByType_WithInvalidGuidRoute_ReturnsNotFound()
    {
        var tagService = Substitute.For<ITagService>();

        await using var factory = CreateFactory(tagService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/tags/by-type/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetTagsByType_WhenTagTypeMissing_ReturnsNotFound()
    {
        var tagTypeId = Guid.NewGuid();
        var tagService = Substitute.For<ITagService>();
        tagService.GetTagsByTypeAsync(tagTypeId)
            .Returns(_ => Task.FromException<IReadOnlyList<TagDto>>(new NotFoundException("Tag type missing.")));

        await using var factory = CreateFactory(tagService);
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync($"/api/tags/by-type/{tagTypeId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static TestWebApplicationFactory CreateFactory(ITagService tagService)
    {
        return new TestWebApplicationFactory(services =>
        {
            services.RemoveAll<ITagService>();
            services.AddSingleton(tagService);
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
