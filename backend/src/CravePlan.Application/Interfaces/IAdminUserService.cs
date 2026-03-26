using CravePlan.Application.DTOs.Admin;
using CravePlan.Application.DTOs.Owners;

namespace CravePlan.Application.Interfaces;

public interface IAdminUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(UserSearchQueryDto query);

    Task<UserDto> GetByIdAsync(string id);

    Task<UserDto> CreateInviteAsync(CreateUserInviteDto dto);

    Task<UserDto> UpdateAsync(string id, UpdateUserDto dto);

    Task DeactivateAsync(string id);

    Task<OwnerDto> PromoteToOwnerAsync(string id);
}