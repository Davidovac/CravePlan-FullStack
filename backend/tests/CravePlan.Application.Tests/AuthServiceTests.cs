using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Auth;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class AuthServiceTests
{
    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IUserService _userService = Substitute.For<IUserService>();

    public AuthServiceTests()
    {
        _unitOfWork.Customers.Returns(_customerRepository);
    }

    [Fact]
    public async Task RegisterAsync_WithValidPayload_AssignsCustomerRoleAndCreatesCustomer()
    {
        var service = CreateService();
        var request = new RegisterRequestDto
        {
            Email = "jane@example.com",
            Password = "SecurePass1!",
            ConfirmPassword = "SecurePass1!",
            FirstName = "Jane",
            LastName = "Doe",
            PhoneNumber = "+38160123456",
        };

        _userService.RegisterAsync(request.Email, request.Password, request.FirstName, request.LastName, request.PhoneNumber)
            .Returns((true, "user-1", null as IEnumerable<string>));
        _tokenService.GenerateToken("user-1", request.Email, [RoleNames.Customer]).Returns("jwt-token");

        var result = await service.RegisterAsync(request);

        Assert.True(result.Success);
        Assert.Equal("user-1", result.UserId);
        Assert.Equal([RoleNames.Customer], result.Roles);
        Assert.Equal("jwt-token", result.Token);
        await _userService.Received(1).RegisterAsync(request.Email, request.Password, request.FirstName, request.LastName, request.PhoneNumber);
        await _userService.Received(1).AssignRoleAsync("user-1", RoleNames.Customer);
        await _unitOfWork.Customers.Received(1).AddAsync(Arg.Is<Customer>(customer => customer.UserId == "user-1"));
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task RegisterAsync_WithOptionalPhoneNumberMissing_PassesNullToUserService()
    {
        var service = CreateService();
        var request = new RegisterRequestDto
        {
            Email = "jane@example.com",
            Password = "SecurePass1!",
            ConfirmPassword = "SecurePass1!",
            FirstName = "Jane",
            LastName = "Doe",
            PhoneNumber = null,
        };

        _userService.RegisterAsync(request.Email, request.Password, request.FirstName, request.LastName, null)
            .Returns((true, "user-1", null as IEnumerable<string>));
        _tokenService.GenerateToken("user-1", request.Email, [RoleNames.Customer]).Returns("jwt-token");

        var result = await service.RegisterAsync(request);

        Assert.True(result.Success);
        await _userService.Received(1).RegisterAsync(request.Email, request.Password, request.FirstName, request.LastName, null);
    }

    [Fact]
    public async Task RegisterAsync_WhenPasswordsDoNotMatch_ReturnsFailureWithoutCallingDependencies()
    {
        var service = CreateService();

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Email = "jane@example.com",
            Password = "SecurePass1!",
            ConfirmPassword = "DifferentPass1!",
            FirstName = "Jane",
            LastName = "Doe",
        });

        Assert.False(result.Success);
        Assert.Contains("Passwords do not match.", result.Errors ?? []);
        await _userService.DidNotReceiveWithAnyArgs().RegisterAsync(default!, default!);
    }

    [Fact]
    public async Task RegisterAsync_WhenUserCreationFails_PropagatesErrors()
    {
        var service = CreateService();
        _userService.RegisterAsync("jane@example.com", "SecurePass1!", "Jane", "Doe", null)
            .Returns((false, null, new[] { "Email is already in use." }));

        var result = await service.RegisterAsync(new RegisterRequestDto
        {
            Email = "jane@example.com",
            Password = "SecurePass1!",
            ConfirmPassword = "SecurePass1!",
            FirstName = "Jane",
            LastName = "Doe",
        });

        Assert.False(result.Success);
        Assert.Contains("Email is already in use.", result.Errors ?? []);
        await _unitOfWork.Customers.DidNotReceiveWithAnyArgs().AddAsync(default!);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        var service = CreateService();
        _userService.ValidateLoginAsync("jane@example.com", "SecurePass1!")
            .Returns((true, "user-1", RoleNames.Customer, null));
        _tokenService.GenerateToken("user-1", "jane@example.com", [RoleNames.Customer]).Returns("jwt-token");

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = "jane@example.com",
            Password = "SecurePass1!",
        });

        Assert.True(result.Success);
        Assert.Equal("jwt-token", result.Token);
        Assert.Equal([RoleNames.Customer], result.Roles);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ReturnsGenericError()
    {
        var service = CreateService();
        _userService.ValidateLoginAsync("jane@example.com", "bad-password")
            .Returns((false, null, null, "Invalid email or password."));

        var result = await service.LoginAsync(new LoginRequestDto
        {
            Email = "jane@example.com",
            Password = "bad-password",
        });

        Assert.False(result.Success);
        Assert.Contains("Invalid email or password.", result.Errors ?? []);
    }

    private AuthService CreateService()
    {
        return new AuthService(_userService, _tokenService, _unitOfWork);
    }
}