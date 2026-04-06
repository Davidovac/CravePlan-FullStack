using CravePlan.Application.DTOs.Tables;

namespace CravePlan.Application.Interfaces;

public interface ITableService
{
    Task<IReadOnlyList<TableDto>> GetByRestaurantIdAsync(Guid restaurantId);

    Task<IReadOnlyList<TableDto>> SaveBatchAsync(Guid restaurantId, UpdateTableBatchDto dto);
}