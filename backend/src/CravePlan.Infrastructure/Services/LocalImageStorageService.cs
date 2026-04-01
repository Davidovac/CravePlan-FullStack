using System.ComponentModel.DataAnnotations;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace CravePlan.Infrastructure.Services;

public sealed class LocalImageStorageService : IImageStorageService
{
    private const long MaxFileSizeInBytes = 5_242_880;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly string _webRootPath;

    public LocalImageStorageService(IWebHostEnvironment environment)
    {
        _webRootPath = environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(_webRootPath))
        {
            _webRootPath = Path.Combine(environment.ContentRootPath, "wwwroot");
        }
    }

    public async Task<string> SaveAsync(IFormFile file, Guid restaurantId)
    {
        ArgumentNullException.ThrowIfNull(file);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            throw new ValidationException("Only .jpg, .jpeg, .png, and .webp files are allowed.");
        }

        if (file.Length > MaxFileSizeInBytes)
        {
            throw new ValidationException("Image files must be 5 MB or smaller.");
        }

        var restaurantDirectory = Path.Combine(_webRootPath, "images", "restaurant-uploads", restaurantId.ToString());
        Directory.CreateDirectory(restaurantDirectory);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var physicalPath = Path.Combine(restaurantDirectory, fileName);

        await using var stream = File.Create(physicalPath);
        await file.CopyToAsync(stream);

        return $"/images/restaurant-uploads/{restaurantId}/{fileName}";
    }

    public async Task<string> SaveDishImageAsync(IFormFile file, Guid menuId)
    {
        ArgumentNullException.ThrowIfNull(file);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            throw new ValidationException("Only .jpg, .jpeg, .png, and .webp files are allowed.");
        }

        if (file.Length > MaxFileSizeInBytes)
        {
            throw new ValidationException("Image files must be 5 MB or smaller.");
        }

        var dishImageDirectory = Path.Combine(_webRootPath, "images", "dish-uploads", menuId.ToString());
        Directory.CreateDirectory(dishImageDirectory);

        var extensionSafeName = Path.GetFileNameWithoutExtension(file.FileName);
        var sanitizedStem = string.Join('-', extensionSafeName
            .Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        if (string.IsNullOrWhiteSpace(sanitizedStem))
        {
            sanitizedStem = Guid.NewGuid().ToString("N");
        }

        var fileName = $"{sanitizedStem}-{Guid.NewGuid():N}{extension}";
        var physicalPath = Path.Combine(dishImageDirectory, fileName);

        await using var stream = File.Create(physicalPath);
        await file.CopyToAsync(stream);

        return $"/images/dish-uploads/{menuId}/{fileName}";
    }

    public Task DeleteAsync(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return Task.CompletedTask;
        }

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var physicalPath = Path.Combine(_webRootPath, relativePath);

        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }

        return Task.CompletedTask;
    }
}
