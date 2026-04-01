using Microsoft.AspNetCore.Http;

namespace CravePlan.Application.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveAsync(IFormFile file, Guid restaurantId);

    Task<string> SaveDishImageAsync(IFormFile file, Guid menuId);

    Task DeleteAsync(string imageUrl);
}
