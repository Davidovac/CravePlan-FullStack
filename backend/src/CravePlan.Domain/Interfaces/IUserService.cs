namespace CravePlan.Domain.Interfaces;

public interface IUserService
{
    Task<(bool Success, string? UserId, IEnumerable<string>? Errors)> RegisterAsync(
        string email,
        string password,
        string firstName = "",
        string lastName = "",
        string? phoneNumber = null);

    Task<(bool Success, string? UserId, string? Role, string? Error)> ValidateLoginAsync(string email, string password);

    Task<UserAccountInfo?> GetByIdAsync(string userId);

    Task<UserAccountInfo?> GetByEmailAsync(string email);

    Task<IReadOnlyList<UserAccountInfo>> SearchAsync(string? query, int page, int pageSize);

    Task<IReadOnlyList<string>> GetRolesAsync(string userId);

    Task AssignRoleAsync(string userId, string roleName);

    Task RemoveRoleAsync(string userId, string roleName);

    Task<bool> IsInRoleAsync(string userId, string roleName);

    Task UpdateAsync(string userId, string email, string firstName, string lastName, string? phoneNumber = null);

    Task SetDeactivatedAsync(string userId, bool isDeactivated);

    Task<string> GeneratePasswordResetTokenAsync(string userId);

    Task<bool> UserExistsAsync(string userId);
}