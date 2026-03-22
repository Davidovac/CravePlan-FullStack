namespace CravePlan.Domain.Interfaces;

public interface IUserService
{
    Task<(bool Success, string? UserId, IEnumerable<string>? Errors)> RegisterAsync(string email, string password);

    Task<(bool Success, string? UserId, string? Role, string? Error)> ValidateLoginAsync(string email, string password);

    Task AssignRoleAsync(string userId, string roleName);

    Task<bool> UserExistsAsync(string userId);
}