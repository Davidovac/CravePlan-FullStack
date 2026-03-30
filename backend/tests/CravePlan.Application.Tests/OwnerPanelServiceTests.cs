using CravePlan.Application.DTOs.OwnerPanel;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class OwnerPanelServiceTests
{
    private readonly IOwnerPlanRepository _ownerPlanRepository = Substitute.For<IOwnerPlanRepository>();
    private readonly IOwnerRepository _ownerRepository = Substitute.For<IOwnerRepository>();
    private readonly IPlanRepository _planRepository = Substitute.For<IPlanRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public OwnerPanelServiceTests()
    {
        _unitOfWork.OwnerPlans.Returns(_ownerPlanRepository);
        _unitOfWork.Owners.Returns(_ownerRepository);
        _unitOfWork.Plans.Returns(_planRepository);
    }

    [Fact]
    public async Task GetStatusAsync_ReturnsNoActivePlan_WhenOwnerHasNoActiveSubscription()
    {
        var owner = new Owner("owner-user");
        var service = CreateService();
        _ownerRepository.GetByUserIdAsync(owner.UserId).Returns(owner);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(owner.Id).Returns((OwnerPlan?)null);

        var result = await service.GetStatusAsync(owner.UserId);

        Assert.False(result.HasActivePlan);
        Assert.Null(result.ActivePlan);
    }

    [Fact]
    public async Task GetStatusAsync_ReturnsTrialStatus_WhenTrialEndsAtIsInFuture()
    {
        var owner = new Owner("trial-user");
        var plan = new Plan("Origin", "Starter", 1, 2, 3000, true, 7, true);
        var ownerPlan = new OwnerPlan(owner.Id, plan.Id, DateTime.UtcNow.AddDays(-1), null, DateTime.UtcNow.AddDays(6), 1, 2, true, false, plan.Features);
        var service = CreateService();

        _ownerRepository.GetByUserIdAsync(owner.UserId).Returns(owner);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(owner.Id).Returns(ownerPlan);
        _planRepository.GetByIdAsync(plan.Id).Returns(plan);

        var result = await service.GetStatusAsync(owner.UserId);

        Assert.True(result.HasActivePlan);
        Assert.Equal("Trial", result.ActivePlan!.Status);
    }

    [Fact]
    public async Task GetStatusAsync_ReturnsActiveStatus_WhenTrialHasExpired()
    {
        var owner = new Owner("active-user");
        var plan = new Plan("Rising Force", "Growth", 3, 3, 6000, true, 14, true);
        var ownerPlan = new OwnerPlan(owner.Id, plan.Id, DateTime.UtcNow.AddDays(-30), null, DateTime.UtcNow.AddDays(-1), 3, 3, true, false, plan.Features);
        var service = CreateService();

        _ownerRepository.GetByUserIdAsync(owner.UserId).Returns(owner);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(owner.Id).Returns(ownerPlan);
        _planRepository.GetByIdAsync(plan.Id).Returns(plan);

        var result = await service.GetStatusAsync(owner.UserId);

        Assert.True(result.HasActivePlan);
        Assert.Equal("Active", result.ActivePlan!.Status);
    }

    [Fact]
    public async Task SubscribeAsync_CreatesOwnerPlanWithTrialEndDate()
    {
        var owner = new Owner("owner-user");
        var plan = new Plan("Origin", "Starter", 1, 2, 3000, true, 7, true);
        var service = CreateService();

        _ownerRepository.GetByUserIdAsync(owner.UserId).Returns(owner);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(owner.Id).Returns((OwnerPlan?)null);
        _planRepository.GetByIdAsync(plan.Id).Returns(plan);
        _ownerPlanRepository.AddAsync(Arg.Any<OwnerPlan>()).Returns(call => call.Arg<OwnerPlan>());

        var result = await service.SubscribeAsync(owner.UserId, new SubscribeToPlanDto { PlanId = plan.Id });

        Assert.Equal(plan.Id, result.PlanId);
        Assert.Equal("Origin", result.PlanName);
        Assert.Equal("Trial", result.Status);
        Assert.NotNull(result.TrialEndsAt);
        Assert.InRange(result.TrialEndsAt!.Value, result.StartedAt.AddDays(7).AddSeconds(-1), result.StartedAt.AddDays(7).AddSeconds(1));
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task SubscribeAsync_WhenOwnerAlreadyHasActivePlan_ThrowsConflictException()
    {
        var owner = new Owner("owner-user");
        var plan = new Plan("Origin", "Starter", 1, 2, 3000, true, 7, true);
        var activeOwnerPlan = new OwnerPlan(owner.Id, plan.Id, DateTime.UtcNow, null, DateTime.UtcNow.AddDays(7), 1, 2, true, false, plan.Features);
        var service = CreateService();

        _ownerRepository.GetByUserIdAsync(owner.UserId).Returns(owner);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(owner.Id).Returns(activeOwnerPlan);

        var action = () => service.SubscribeAsync(owner.UserId, new SubscribeToPlanDto { PlanId = plan.Id });

        await Assert.ThrowsAsync<ConflictException>(action);
    }

    [Fact]
    public async Task SubscribeAsync_WhenPlanIsMissing_ThrowsNotFoundException()
    {
        var owner = new Owner("owner-user");
        var missingPlanId = Guid.NewGuid();
        var service = CreateService();

        _ownerRepository.GetByUserIdAsync(owner.UserId).Returns(owner);
        _ownerPlanRepository.GetActiveByOwnerIdAsync(owner.Id).Returns((OwnerPlan?)null);
        _planRepository.GetByIdAsync(missingPlanId).Returns((Plan?)null);

        var action = () => service.SubscribeAsync(owner.UserId, new SubscribeToPlanDto { PlanId = missingPlanId });

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task SubscribeAsync_WhenOwnerIsMissing_ThrowsNotFoundException()
    {
        var service = CreateService();

        _ownerRepository.GetByUserIdAsync("missing-user").Returns((Owner?)null);

        var action = () => service.SubscribeAsync("missing-user", new SubscribeToPlanDto { PlanId = Guid.NewGuid() });

        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    private OwnerPanelService CreateService()
    {
        return new OwnerPanelService(_unitOfWork);
    }
}