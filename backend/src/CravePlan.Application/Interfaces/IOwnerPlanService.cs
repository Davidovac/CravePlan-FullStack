using System.Text.Json;
using CravePlan.Application.DTOs.OwnerPlans;

namespace CravePlan.Application.Interfaces;

public interface IOwnerPlanService
{
    Task<IReadOnlyList<OwnerPlanDto>> GetByOwnerIdAsync(Guid ownerId);

    Task<OwnerPlanDto?> GetByIdAsync(Guid id);

    Task<OwnerPlanDto?> GetActiveByOwnerIdAsync(Guid ownerId);

    Task<(OwnerPlanDto? OwnerPlan, CreateOwnerPlanError? Error)> CreateAsync(CreateOwnerPlanDto dto);

    Task<bool> CancelAsync(Guid id);

    Task<Dictionary<string, JsonElement>?> GetEffectiveFeaturesAsync(Guid ownerPlanId);
}

public enum CreateOwnerPlanError
{
    OwnerNotFound,
    PlanNotFound,
    ActivePlanAlreadyExists,
}