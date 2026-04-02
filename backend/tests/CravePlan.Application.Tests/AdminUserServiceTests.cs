using CravePlan.Application.DTOs.Admin;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Common;
using CravePlan.Application.Services;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class AdminUserServiceTests
{
    private readonly IEmailService _emailService = Substitute.For<IEmailService>();
    private readonly IOwnerService _ownerService = Substitute.For<IOwnerService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IUserService _userService = Substitute.For<IUserService>();

    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly IOwnerRepository _ownerRepository = Substitute.For<IOwnerRepository>();
    private readonly IOwnerPlanRepository _ownerPlanRepository = Substitute.For<IOwnerPlanRepository>();
    private readonly IRestaurantRepository _restaurantRepository = Substitute.For<IRestaurantRepository>();

    public AdminUserServiceTests()
    {
        _unitOfWork.Customers.Returns(_customerRepository);
        _unitOfWork.Owners.Returns(_ownerRepository);
        _unitOfWork.OwnerPlans.Returns(_ownerPlanRepository);
        _unitOfWork.Restaurants.Returns(_restaurantRepository);
    }

    [Fact]
    public async Task CreateInviteAsync_CreatesCustomerAndSendsInvite()
    {
        var service = CreateService();
        _userService.GetByEmailAsync("newuser@example.com").Returns((UserAccountInfo?)null);
        _userService.RegisterAsync("newuser@example.com", Arg.Any<string>(), "Jane", "Doe")
            .Returns((true, "user-1", null as IEnumerable<string>));
        _userService.GeneratePasswordResetTokenAsync("user-1").Returns("token-123");
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo
        {
            Id = "user-1",
            Email = "newuser@example.com",
            FirstName = "Jane",
            LastName = "Doe",
            Roles = ["Customer"],
        });

        var result = await service.CreateInviteAsync(new CreateUserInviteDto
        {
            Email = "newuser@example.com",
            FirstName = "Jane",
            LastName = "Doe",
        });

        Assert.Equal("user-1", result.Id);
        await _customerRepository.Received(1).AddAsync(Arg.Is<Customer>(customer => customer.UserId == "user-1"));
        await _unitOfWork.Received(1).CommitAsync();
        await _emailService.Received(1).SendInviteAsync("newuser@example.com", "Jane", Arg.Is<string>(url => url.Contains("token-123", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task UpdateAsync_PassesPhoneNumberToUserService()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(
            new UserAccountInfo
            {
                Id = "user-1",
                Email = "jane@example.com",
                PhoneNumber = "+38164123456",
                FirstName = "Jane",
                LastName = "Doe",
                Roles = ["Customer"],
            },
            new UserAccountInfo
            {
                Id = "user-1",
                Email = "jane@example.com",
                PhoneNumber = "+38164123456",
                FirstName = "Jane",
                LastName = "Doe",
                Roles = ["Customer"],
            });
        _userService.GetByEmailAsync("jane@example.com").Returns((UserAccountInfo?)null);

        await service.UpdateAsync(
            "user-1",
            new UpdateUserDto
            {
                Email = "jane@example.com",
                PhoneNumber = "+38164123456",
                FirstName = "Jane",
                LastName = "Doe",
            });

        await _userService.Received(1).UpdateAsync("user-1", "jane@example.com", "Jane", "Doe", "+38164123456");
    }

    [Fact]
    public async Task DeactivateAsync_WhenOwnerHasActiveResources_ThrowsBusinessRuleViolationException()
    {
        var service = CreateService();
        var owner = new Owner("user-1");
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo { Id = "user-1", Email = "owner@example.com" });
        _ownerRepository.GetByUserIdAsync("user-1").Returns(owner);
        _restaurantRepository.CountByOwnerIdAsync(owner.Id).Returns(1);

        var action = () => service.DeactivateAsync("user-1");

        await Assert.ThrowsAsync<BusinessRuleViolationException>(action);
    }

    [Fact]
    public async Task ActivateAsync_WhenUserIsDeactivated_ClearsDeactivatedFlag()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo
        {
            Id = "user-1",
            Email = "jane@example.com",
            IsDeactivated = true,
        });

        await service.ActivateAsync("user-1");

        await _userService.Received(1).SetDeactivatedAsync("user-1", false);
    }

    [Fact]
    public async Task ActivateAsync_WhenUserIsAlreadyActive_ThrowsBadRequestException()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo
        {
            Id = "user-1",
            Email = "jane@example.com",
            IsDeactivated = false,
        });

        var action = () => service.ActivateAsync("user-1");

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task ActivateAsync_WhenUserIsMissing_ThrowsNotFoundException()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns((UserAccountInfo?)null);

        var action = () => service.ActivateAsync("user-1");

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task DemoteToUserAsync_WhenOwnerRoleExists_RemovesOwnerRole()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo { Id = "user-1", Email = "owner@example.com" });
        _userService.IsInRoleAsync("user-1", RoleNames.Owner).Returns(true);

        await service.DemoteToUserAsync("user-1");

        await _userService.Received(1).RemoveRoleAsync("user-1", RoleNames.Owner);
    }

    [Fact]
    public async Task DemoteToUserAsync_WhenUserIsNotOwner_ThrowsBadRequestException()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo { Id = "user-1", Email = "user@example.com" });
        _userService.IsInRoleAsync("user-1", RoleNames.Owner).Returns(false);

        var action = () => service.DemoteToUserAsync("user-1");

        await Assert.ThrowsAsync<BadRequestException>(action);
    }

    [Fact]
    public async Task DemoteToUserAsync_WhenUserIsMissing_ThrowsNotFoundException()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns((UserAccountInfo?)null);

        var action = () => service.DemoteToUserAsync("user-1");

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task PromoteToOwnerAsync_WhenUserIsAlreadyOwner_ThrowsConflictException()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo { Id = "user-1", Email = "owner@example.com" });
        _userService.IsInRoleAsync("user-1", Arg.Any<string>()).Returns(true);

        var action = () => service.PromoteToOwnerAsync("user-1");

        await Assert.ThrowsAsync<ConflictException>(action);
    }

    [Fact]
    public async Task PromoteToOwnerAsync_WhenOwnerRecordAlreadyExists_ReassignsOwnerRole()
    {
        var service = CreateService();
        _userService.GetByIdAsync("user-1").Returns(new UserAccountInfo { Id = "user-1", Email = "owner@example.com" });
        _userService.IsInRoleAsync("user-1", RoleNames.Owner).Returns(false);
        _ownerService.GetByUserIdAsync("user-1").Returns(new OwnerDto
        {
            Id = Guid.NewGuid(),
            UserId = "user-1",
            CreatedAt = DateTime.UtcNow,
        });

        var result = await service.PromoteToOwnerAsync("user-1");

        Assert.Equal("user-1", result.UserId);
        await _userService.Received(1).AssignRoleAsync("user-1", RoleNames.Owner);
    }

    private AdminUserService CreateService()
    {
        return new AdminUserService(_userService, _ownerService, _unitOfWork, _emailService);
    }
}