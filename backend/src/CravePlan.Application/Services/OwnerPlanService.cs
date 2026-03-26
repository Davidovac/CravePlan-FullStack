using System.Text.Json;
using CravePlan.Application.DTOs.Admin;
using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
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

    public async Task<OwnerPlanDto> CreateAsync(Guid ownerId, AssignPlanDto dto)
    {
        var owner = await _unitOfWork.Owners.GetByIdAsync(ownerId);
        if (owner is null)
        {
            throw new NotFoundException($"Owner with id '{ownerId}' was not found.");
        }

        var plan = await _unitOfWork.Plans.GetByIdAsync(dto.PlanId);
        if (plan is null)
        {
            throw new NotFoundException($"Plan with id '{dto.PlanId}' was not found.");
        }

        var activePlan = await _unitOfWork.OwnerPlans.GetActiveByOwnerIdAsync(ownerId);
        if (activePlan is not null)
        {
            throw new ConflictException($"Owner '{ownerId}' already has an active plan.");
        }

        var createdOwnerPlan = await _unitOfWork.OwnerPlans.AddAsync(new OwnerPlan(
            ownerId,
            dto.PlanId,
            DateTime.UtcNow,
            null,
            null,
            plan.MaxRestaurants,
            plan.MaxMenusPerRestaurant,
            plan.ReservationEnabled,
            true,
            plan.Features));

        await _unitOfWork.CommitAsync();
        return _mapper.Map<OwnerPlanDto>(createdOwnerPlan);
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

    public async Task<OwnerPlanDto> AddFeatureOverrideAsync(Guid ownerPlanId, AddFeatureOverrideDto dto)
    {
        var ownerPlan = await _unitOfWork.OwnerPlans.GetByIdAsync(ownerPlanId);
        if (ownerPlan is null)
        {
            throw new NotFoundException($"Owner plan with id '{ownerPlanId}' was not found.");
        }

        var plan = await _unitOfWork.Plans.GetByIdAsync(ownerPlan.PlanId);
        if (plan is null)
        {
            throw new NotFoundException($"Plan with id '{ownerPlan.PlanId}' was not found.");
        }

        ownerPlan.AddFeatureOverride(dto.Key, dto.Value, plan.Features);
        await _unitOfWork.OwnerPlans.UpdateAsync(ownerPlan);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<OwnerPlanDto>(ownerPlan);
    }

    public async Task<Dictionary<string, JsonElement>?> GetEffectiveFeaturesAsync(Guid ownerPlanId)
    {
        var ownerPlan = await _unitOfWork.OwnerPlans.GetByIdAsync(ownerPlanId);
        return ownerPlan?.GetEffectiveFeatures();
    }
}