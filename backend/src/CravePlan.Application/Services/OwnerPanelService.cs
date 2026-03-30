using CravePlan.Application.DTOs.OwnerPanel;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Enums;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class OwnerPanelService : IOwnerPanelService
{
    private readonly IUnitOfWork _unitOfWork;

    public OwnerPanelService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OwnerPanelStatusDto> GetStatusAsync(string userId)
    {
        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId);
        if (owner is null)
        {
            throw new NotFoundException($"Owner for user '{userId}' was not found.");
        }

        var activeOwnerPlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(owner.Id);
        if (activeOwnerPlan is null)
        {
            return new OwnerPanelStatusDto
            {
                HasActivePlan = false,
            };
        }

        var plan = await _unitOfWork.Plans.GetByIdAsync(activeOwnerPlan.PlanId);
        if (plan is null)
        {
            throw new NotFoundException($"Plan '{activeOwnerPlan.PlanId}' for the active owner subscription was not found.");
        }

        return new OwnerPanelStatusDto
        {
            HasActivePlan = true,
            ActivePlan = MapSummary(activeOwnerPlan, plan),
        };
    }

    public async Task<ActiveOwnerPlanSummaryDto> SubscribeAsync(string userId, SubscribeToPlanDto dto)
    {
        if (dto.PlanId == Guid.Empty)
        {
            throw new BadRequestException("PlanId is required.");
        }

        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId);
        if (owner is null)
        {
            throw new NotFoundException($"Owner for user '{userId}' was not found.");
        }

        var activeOwnerPlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(owner.Id);
        if (activeOwnerPlan is not null)
        {
            throw new ConflictException("Owner already has an active subscription.");
        }

        var plan = await _unitOfWork.Plans.GetByIdAsync(dto.PlanId);
        if (plan is null || !plan.IsActive)
        {
            throw new NotFoundException("Plan not found.");
        }

        var startedAt = DateTime.UtcNow;
        DateTime? trialEndsAt = plan.TrialDays > 0 ? startedAt.AddDays(plan.TrialDays) : null;
        var ownerPlan = new OwnerPlan(
            owner.Id,
            plan.Id,
            startedAt,
            null,
            trialEndsAt,
            plan.MaxRestaurants,
            plan.MaxMenusPerRestaurant,
            plan.ReservationEnabled,
            false,
            plan.Features);

        await _unitOfWork.OwnerPlans.AddAsync(ownerPlan);
        await _unitOfWork.CommitAsync();

        return MapSummary(ownerPlan, plan);
    }

    private static ActiveOwnerPlanSummaryDto MapSummary(OwnerPlan ownerPlan, Plan plan)
    {
        return new ActiveOwnerPlanSummaryDto
        {
            Id = ownerPlan.Id,
            PlanId = ownerPlan.PlanId,
            PlanName = plan.Name,
            Status = GetStatus(ownerPlan).ToString(),
            TrialEndsAt = ownerPlan.TrialEndsAt,
            StartedAt = ownerPlan.StartedAt,
            MaxRestaurants = ownerPlan.MaxRestaurants,
            MaxMenusPerRestaurant = ownerPlan.MaxMenusPerRestaurant,
        };
    }

    private static SubscriptionStatus GetStatus(OwnerPlan ownerPlan)
    {
        if (ownerPlan.TrialEndsAt.HasValue && ownerPlan.TrialEndsAt.Value > DateTime.UtcNow)
        {
            return SubscriptionStatus.Trial;
        }

        return SubscriptionStatus.Active;
    }
}