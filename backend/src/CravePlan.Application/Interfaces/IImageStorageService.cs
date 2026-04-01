using Microsoft.AspNetCore.Http;

namespace CravePlan.Application.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveAsync(IFormFile file, Guid restaurantId);

    Task DeleteAsync(string imageUrl);
}
