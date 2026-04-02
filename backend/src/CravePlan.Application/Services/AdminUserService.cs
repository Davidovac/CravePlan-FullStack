using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Admin;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class AdminUserService : IAdminUserService
{
    private readonly IEmailService _emailService;
    private readonly IOwnerService _ownerService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public AdminUserService(IUserService userService, IOwnerService ownerService, IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _userService = userService;
        _ownerService = ownerService;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(UserSearchQueryDto query)
    {
        var users = await _userService.SearchAsync(query.Query, query.Page, query.PageSize);
        return users.Select(MapUser).ToArray();
    }

    public async Task<UserDto> GetByIdAsync(string id)
    {
        var user = await _userService.GetByIdAsync(id)
            ?? throw new NotFoundException($"User '{id}' was not found.");

        return MapUser(user);
    }

    public async Task<UserDto> CreateInviteAsync(CreateUserInviteDto dto)
    {
        var existingUser = await _userService.GetByEmailAsync(dto.Email);
        if (existingUser is not null)
        {
            throw new ConflictException($"User with email '{dto.Email}' already exists.");
        }

        var temporaryPassword = $"Temp!{Guid.NewGuid():N}A1";
        var result = await _userService.RegisterAsync(dto.Email, temporaryPassword, dto.FirstName, dto.LastName);
        if (!result.Success || string.IsNullOrWhiteSpace(result.UserId))
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors ?? ["Unable to create invited user."]));
        }

        await _userService.AssignRoleAsync(result.UserId, RoleNames.Customer);
        await _unitOfWork.Customers.AddAsync(new Customer(result.UserId));
        await _unitOfWork.CommitAsync();

        var resetToken = await _userService.GeneratePasswordResetTokenAsync(result.UserId);
        var frontendBaseUrl = Environment.GetEnvironmentVariable("CRAVEPLAN_FRONTEND_URL") ?? "http://localhost:5173";
        var inviteUrl = $"{frontendBaseUrl.TrimEnd('/')}/set-password?token={Uri.EscapeDataString(resetToken)}&email={Uri.EscapeDataString(dto.Email)}";
        await _emailService.SendInviteAsync(dto.Email, dto.FirstName, inviteUrl);

        return await GetByIdAsync(result.UserId);
    }

    public async Task<UserDto> UpdateAsync(string id, UpdateUserDto dto)
    {
        var existingUser = await _userService.GetByIdAsync(id)
            ?? throw new NotFoundException($"User '{id}' was not found.");

        var conflictingUser = await _userService.GetByEmailAsync(dto.Email);
        if (conflictingUser is not null && !string.Equals(conflictingUser.Id, id, StringComparison.Ordinal))
        {
            throw new ConflictException($"User with email '{dto.Email}' already exists.");
        }

        await _userService.UpdateAsync(id, dto.Email, dto.FirstName, dto.LastName, dto.PhoneNumber);
        return await GetByIdAsync(existingUser.Id);
    }

    public async Task ActivateAsync(string id)
    {
        var user = await _userService.GetByIdAsync(id)
            ?? throw new NotFoundException($"User '{id}' was not found.");

        if (!user.IsDeactivated)
        {
            throw new BadRequestException($"User '{id}' is already active.");
        }

        await _userService.SetDeactivatedAsync(id, false);
    }

    public async Task DeactivateAsync(string id)
    {
        var user = await _userService.GetByIdAsync(id)
            ?? throw new NotFoundException($"User '{id}' was not found.");

        var owner = await _unitOfWork.Owners.GetByUserIdAsync(user.Id);
        if (owner is not null)
        {
            var restaurantCount = await _unitOfWork.Restaurants.CountByOwnerIdAsync(owner.Id);
            var activePlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(owner.Id);
            if (restaurantCount > 0 || activePlan is not null)
            {
                throw new BusinessRuleViolationException("Cannot deactivate a user who still has active owner resources.");
            }
        }

        await _userService.SetDeactivatedAsync(id, true);
    }

    public async Task DemoteToUserAsync(string id)
    {
        _ = await _userService.GetByIdAsync(id)
            ?? throw new NotFoundException($"User '{id}' was not found.");

        if (!await _userService.IsInRoleAsync(id, RoleNames.Owner))
        {
            throw new BadRequestException($"User '{id}' is not an owner.");
        }

        await _userService.RemoveRoleAsync(id, RoleNames.Owner);
    }

    public async Task<OwnerDto> PromoteToOwnerAsync(string id)
    {
        var user = await _userService.GetByIdAsync(id)
            ?? throw new NotFoundException($"User '{id}' was not found.");

        if (await _userService.IsInRoleAsync(id, RoleNames.Owner))
        {
            throw new ConflictException($"User '{id}' is already an owner.");
        }

        var existingOwner = await _ownerService.GetByUserIdAsync(user.Id);
        if (existingOwner is not null)
        {
            await _userService.AssignRoleAsync(id, RoleNames.Owner);
            return existingOwner;
        }

        return await _ownerService.CreateAsync(id);
    }

    private static UserDto MapUser(UserAccountInfo user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = user.Roles,
            IsDeactivated = user.IsDeactivated,
        };
    }
}