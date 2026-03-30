using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Auth;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public AuthService(
        IUserService userService,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userService = userService;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterRequestDto dto)
    {
        if (!string.Equals(dto.Password, dto.ConfirmPassword, StringComparison.Ordinal))
        {
            return Failure("Passwords do not match.");
        }

        var registerResult = await _userService.RegisterAsync(dto.Email, dto.Password, dto.FirstName, dto.LastName, dto.PhoneNumber);
        if (!registerResult.Success || string.IsNullOrWhiteSpace(registerResult.UserId))
        {
            return Failure(registerResult.Errors?.ToArray() ?? ["Unable to create the account."]);
        }

        await _userService.AssignRoleAsync(registerResult.UserId, RoleNames.Customer);
        await _unitOfWork.Customers.AddAsync(new Customer(registerResult.UserId));
        await _unitOfWork.CommitAsync();

        var token = _tokenService.GenerateToken(registerResult.UserId, dto.Email, [RoleNames.Customer]);

        return new AuthResultDto
        {
            Success = true,
            UserId = registerResult.UserId,
            Email = dto.Email,
            Roles = [RoleNames.Customer],
            Token = token,
        };
    }

    public async Task<AuthResultDto> LoginAsync(LoginRequestDto dto)
    {
        var loginResult = await _userService.ValidateLoginAsync(dto.Email, dto.Password);
        if (!loginResult.Success || string.IsNullOrWhiteSpace(loginResult.UserId) || string.IsNullOrWhiteSpace(loginResult.Role))
        {
            return Failure("Invalid email or password.");
        }

        var roles = await _userService.GetRolesAsync(loginResult.UserId);
        var token = _tokenService.GenerateToken(loginResult.UserId, dto.Email, roles);

        return new AuthResultDto
        {
            Success = true,
            UserId = loginResult.UserId,
            Email = dto.Email,
            Roles = roles,
            Token = token,
        };
    }

    private static AuthResultDto Failure(params string[] errors)
    {
        return new AuthResultDto
        {
            Success = false,
            Errors = errors,
        };
    }
}