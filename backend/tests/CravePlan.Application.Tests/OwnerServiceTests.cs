using AutoMapper;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class OwnerServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly IOwnerRepository _ownerRepository = Substitute.For<IOwnerRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IUserService _userService = Substitute.For<IUserService>();

    public OwnerServiceTests()
    {
        _unitOfWork.Owners.Returns(_ownerRepository);
    }

    [Fact]
    public async Task CreateAsync_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        var service = CreateService();
        _userService.UserExistsAsync("missing-user").Returns(false);

        var action = () => service.CreateAsync("missing-user");

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task CreateAsync_WhenOwnerExists_ThrowsConflictException()
    {
        var service = CreateService();
        _userService.UserExistsAsync("user-1").Returns(true);
        _ownerRepository.GetByUserIdAsync("user-1").Returns(new Owner("user-1"));

        var action = () => service.CreateAsync("user-1");

        await Assert.ThrowsAsync<ConflictException>(action);
    }

    [Fact]
    public async Task CreateAsync_WhenOwnerCreated_AssignsOwnerRoleAndCommits()
    {
        var service = CreateService();
        var owner = new Owner("user-1");
        _userService.UserExistsAsync("user-1").Returns(true);
        _ownerRepository.GetByUserIdAsync("user-1").Returns((Owner?)null);
        _ownerRepository.AddAsync(Arg.Any<Owner>()).Returns(owner);

        var result = await service.CreateAsync("user-1");

        Assert.NotNull(result);
        await _userService.Received(1).AssignRoleAsync("user-1", "Owner");
        await _unitOfWork.Received(1).CommitAsync();
    }

    private OwnerService CreateService()
    {
        return new OwnerService(_unitOfWork, _userService, _mapper);
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(OwnerMappingProfile).Assembly);
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}