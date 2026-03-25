using System.Text.Json;
using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class OwnerPlanService : IOwnerPlanService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public OwnerPlanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<OwnerPlanDto>> GetByOwnerIdAsync(Guid ownerId)
    {
        var ownerPlans = await _unitOfWork.OwnerPlans.GetAllAsync();
        return ownerPlans
            .Where(ownerPlan => ownerPlan.OwnerId == ownerId)
            .Select(_mapper.Map<OwnerPlanDto>)
            .ToArray();
    }

    public async Task<OwnerPlanDto?> GetByIdAsync(Guid id)
    {
        var ownerPlan = await _unitOfWork.OwnerPlans.GetByIdAsync(id);
        return ownerPlan is null ? null : _mapper.Map<OwnerPlanDto>(ownerPlan);
    }

    public async Task<OwnerPlanDto?> GetActiveByOwnerIdAsync(Guid ownerId)
    {
        var ownerPlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(ownerId);
        return ownerPlan is null ? null : _mapper.Map<OwnerPlanDto>(ownerPlan);
    }

    public async Task<(OwnerPlanDto? OwnerPlan, CreateOwnerPlanError? Error)> CreateAsync(CreateOwnerPlanDto dto)
    {
        var owner = await _unitOfWork.Owners.GetByIdAsync(dto.OwnerId);
        if (owner is null)
        {
            return (null, CreateOwnerPlanError.OwnerNotFound);
        }

        var plan = await _unitOfWork.Plans.GetByIdAsync(dto.PlanId);
        if (plan is null)
        {
            return (null, CreateOwnerPlanError.PlanNotFound);
        }

        var activePlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(dto.OwnerId);
        if (activePlan is not null)
        {
            return (null, CreateOwnerPlanError.ActivePlanAlreadyExists);
        }

        var createdOwnerPlan = await _unitOfWork.OwnerPlans.AddAsync(new OwnerPlan(
            dto.OwnerId,
            dto.PlanId,
            dto.StartedAt,
            dto.ExpiresAt,
            dto.TrialEndsAt,
            plan.MaxRestaurants,
            plan.MaxMenusPerRestaurant,
            plan.ReservationEnabled,
            dto.AutoRenew,
            plan.Features));

        await _unitOfWork.CommitAsync();
        return (_mapper.Map<OwnerPlanDto>(createdOwnerPlan), null);
    }

    public async Task<bool> CancelAsync(Guid id)
    {
        var ownerPlan = await _unitOfWork.OwnerPlans.GetByIdAsync(id);
        if (ownerPlan is null)
        {
            return false;
        }

        ownerPlan.Cancel();
        await _unitOfWork.OwnerPlans.UpdateAsync(ownerPlan);
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<Dictionary<string, JsonElement>?> GetEffectiveFeaturesAsync(Guid ownerPlanId)
    {
        var ownerPlan = await _unitOfWork.OwnerPlans.GetByIdAsync(ownerPlanId);
        return ownerPlan?.GetEffectiveFeatures();
    }
}