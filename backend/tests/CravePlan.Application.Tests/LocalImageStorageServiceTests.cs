using System.Text;
using CravePlan.Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class LocalImageStorageServiceTests : IDisposable
{
    private readonly string _rootPath = Path.Combine(Path.GetTempPath(), $"craveplan-images-{Guid.NewGuid():N}");

    [Fact]
    public async Task SaveAsync_CreatesPhysicalFileAndReturnsRelativeUrl()
    {
        var service = CreateService();
        var restaurantId = Guid.NewGuid();
        var file = CreateFormFile("photo.jpg", "test-image");

        var imageUrl = await service.SaveAsync(file, restaurantId);

        var filePath = Path.Combine(_rootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Assert.StartsWith($"/images/restaurant-uploads/{restaurantId}/", imageUrl, StringComparison.Ordinal);
        Assert.True(File.Exists(filePath));
    }

    [Fact]
    public async Task DeleteAsync_RemovesExistingFile()
    {
        var service = CreateService();
        var restaurantId = Guid.NewGuid();
        var imageUrl = await service.SaveAsync(CreateFormFile("photo.png", "delete-me"), restaurantId);
        var filePath = Path.Combine(_rootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        await service.DeleteAsync(imageUrl);

        Assert.False(File.Exists(filePath));
    }

    [Fact]
    public async Task DeleteAsync_WhenFileDoesNotExist_DoesNotThrow()
    {
        var service = CreateService();

        await service.DeleteAsync("/images/restaurant-uploads/missing/photo.webp");
    }

    [Fact]
    public async Task SaveDishImageAsync_CreatesPhysicalFileAndReturnsRelativeUrl()
    {
        var service = CreateService();
        var menuId = Guid.NewGuid();
        var file = CreateFormFile("dish.jpg", "dish-image");

        var imageUrl = await service.SaveDishImageAsync(file, menuId);

        var filePath = Path.Combine(_rootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Assert.StartsWith($"/images/dish-uploads/{menuId}/", imageUrl, StringComparison.Ordinal);
        Assert.True(File.Exists(filePath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_rootPath))
        {
            Directory.Delete(_rootPath, recursive: true);
        }
    }

    private LocalImageStorageService CreateService()
    {
        var environment = Substitute.For<IWebHostEnvironment>();
        environment.WebRootPath.Returns(_rootPath);
        environment.ContentRootPath.Returns(_rootPath);
        return new LocalImageStorageService(environment);
    }

    private static IFormFile CreateFormFile(string fileName, string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg",
        };
    }
}
