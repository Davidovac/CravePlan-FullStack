using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Auth;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ITokenService _tokenService;
    private readonly IUserService _userService;

    public AuthService(
        IUserService userService,
        ITokenService tokenService,
        ICustomerRepository customerRepository)
    {
        _userService = userService;
        _tokenService = tokenService;
        _customerRepository = customerRepository;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterRequestDto dto)
    {
        if (!string.Equals(dto.Password, dto.ConfirmPassword, StringComparison.Ordinal))
        {
            return Failure("Passwords do not match.");
        }

        var registerResult = await _userService.RegisterAsync(dto.Email, dto.Password);
        if (!registerResult.Success || string.IsNullOrWhiteSpace(registerResult.UserId))
        {
            return Failure(registerResult.Errors?.ToArray() ?? ["Unable to create the account."]);
        }

        await _userService.AssignRoleAsync(registerResult.UserId, RoleNames.Customer);
        await _customerRepository.AddAsync(new Customer(registerResult.UserId));

        var token = _tokenService.GenerateToken(registerResult.UserId, dto.Email, RoleNames.Customer);

        return new AuthResultDto
        {
            Success = true,
            UserId = registerResult.UserId,
            Email = dto.Email,
            Role = RoleNames.Customer,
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

        var token = _tokenService.GenerateToken(loginResult.UserId, dto.Email, loginResult.Role);

        return new AuthResultDto
        {
            Success = true,
            UserId = loginResult.UserId,
            Email = dto.Email,
            Role = loginResult.Role,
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