using CravePlan.Application.DTOs.Restaurants;
using Microsoft.AspNetCore.Http;

namespace CravePlan.Application.Interfaces;

public interface IRestaurantService
{
    Task<IReadOnlyList<RestaurantSummaryDto>> GetPublicListAsync(int page, int pageSize);

    Task<RestaurantDetailDto?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<RestaurantDetailDto>> GetByOwnerIdAsync(Guid ownerId);

    Task<RestaurantDetailDto> CreateAsync(Guid ownerId, CreateRestaurantDto dto);

    Task<RestaurantDetailDto?> UpdateAsync(Guid id, UpdateRestaurantDto dto);

    Task<string> AddImageAsync(Guid restaurantId, IFormFile file, string ownerId);

    Task RemoveImageAsync(Guid restaurantId, string imageUrl, string ownerId);

    Task<bool> PublishAsync(Guid id);

    Task<bool> UnpublishAsync(Guid id);

    Task<bool> SuspendAsync(Guid id);

    Task<bool> UnsuspendAsync(Guid id);

    Task<bool> DeleteAsync(Guid id);
}