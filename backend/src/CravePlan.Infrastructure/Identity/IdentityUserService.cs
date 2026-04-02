using CravePlan.Domain.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Identity;

public sealed class IdentityUserService : IUserService
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityUserService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<(bool Success, string? UserId, IEnumerable<string>? Errors)> RegisterAsync(
        string email,
        string password,
        string firstName = "",
        string lastName = "",
        string? phoneNumber = null)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return (false, null, result.Errors.Select(error => error.Description));
        }

        return (true, user.Id, null);
    }

    public async Task<(bool Success, string? UserId, string? Role, string? Error)> ValidateLoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return (false, null, null, "Invalid email or password.");
        }

        if (user.IsDeactivated)
        {
            throw new ForbiddenException("Account has been deactivated.");
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
        if (!passwordResult.Succeeded)
        {
            return (false, null, null, "Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.Contains("Administrator", StringComparer.Ordinal)
            ? "Administrator"
            : roles.FirstOrDefault() ?? "Customer";

        return (true, user.Id, primaryRole, null);
    }

    public async Task<UserAccountInfo?> GetByIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        return user is null ? null : await MapAsync(user);
    }

    public async Task<UserAccountInfo?> GetByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user is null ? null : await MapAsync(user);
    }

    public async Task<IReadOnlyList<UserAccountInfo>> SearchAsync(string? query, int page, int pageSize)
    {
        var normalizedQuery = query?.Trim();
        var usersQuery = _userManager.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(normalizedQuery))
        {
            var loweredQuery = normalizedQuery.ToLower();
            usersQuery = usersQuery.Where(user =>
                user.Email != null && user.Email.ToLower().Contains(loweredQuery) ||
                user.FirstName.ToLower().Contains(loweredQuery) ||
                user.LastName.ToLower().Contains(loweredQuery));
        }

        var users = await usersQuery
            .OrderBy(user => user.Email)
            .Skip(Math.Max(page - 1, 0) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var results = new List<UserAccountInfo>(users.Count);
        foreach (var user in users)
        {
            results.Add(await MapAsync(user));
        }

        return results;
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException($"User '{userId}' was not found.");

        return (await _userManager.GetRolesAsync(user)).ToArray();
    }

    public async Task AssignRoleAsync(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException($"User '{userId}' was not found.");

        if (await _userManager.IsInRoleAsync(user, roleName))
        {
            return;
        }

        var result = await _userManager.AddToRoleAsync(user, roleName);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }

    public async Task RemoveRoleAsync(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException($"User '{userId}' was not found.");

        if (!await _userManager.IsInRoleAsync(user, roleName))
        {
            return;
        }

        var result = await _userManager.RemoveFromRoleAsync(user, roleName);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }

    public async Task<bool> IsInRoleAsync(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        return user is not null && await _userManager.IsInRoleAsync(user, roleName);
    }

    public async Task UpdateAsync(string userId, string email, string firstName, string lastName, string? phoneNumber = null)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException($"User '{userId}' was not found.");

        user.Email = email;
        user.UserName = email;
        user.PhoneNumber = phoneNumber;
        user.FirstName = firstName;
        user.LastName = lastName;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }

    public async Task SetDeactivatedAsync(string userId, bool isDeactivated)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException($"User '{userId}' was not found.");

        user.IsDeactivated = isDeactivated;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }

    public async Task<string> GeneratePasswordResetTokenAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException($"User '{userId}' was not found.");

        return await _userManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task<bool> UserExistsAsync(string userId)
    {
        return await _userManager.FindByIdAsync(userId) is not null;
    }

    private async Task<UserAccountInfo> MapAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return new UserAccountInfo
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsDeactivated = user.IsDeactivated,
            Roles = roles.ToArray(),
        };
    }
}