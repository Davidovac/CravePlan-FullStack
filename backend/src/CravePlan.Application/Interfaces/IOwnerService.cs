using CravePlan.Application.DTOs.Owners;

namespace CravePlan.Application.Interfaces;

public interface IOwnerService
{
    Task<IReadOnlyList<OwnerDto>> GetAllAsync();

    Task<OwnerDto?> GetByIdAsync(Guid id);

    Task<OwnerDto?> GetByUserIdAsync(string userId);

    Task<(OwnerDto? Owner, CreateOwnerError? Error)> CreateAsync(string userId);

    Task<bool> DeleteAsync(Guid id);
}

public enum CreateOwnerError
{
    UserNotFound,
    AlreadyExists,
}