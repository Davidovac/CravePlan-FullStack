using System.Text.Json;
using CravePlan.Application.DTOs.Admin;
using CravePlan.Application.DTOs.OwnerPlans;

namespace CravePlan.Application.Interfaces;

public interface IOwnerPlanService
{
    Task<IReadOnlyList<OwnerPlanDto>> GetByOwnerIdAsync(Guid ownerId);

    Task<OwnerPlanDto?> GetByIdAsync(Guid id);

    Task<OwnerPlanDto?> GetActiveByOwnerIdAsync(Guid ownerId);

    Task<OwnerPlanDto> CreateAsync(Guid ownerId, AssignPlanDto dto);

    Task<bool> CancelAsync(Guid id);

    Task<OwnerPlanDto> AddFeatureOverrideAsync(Guid ownerPlanId, AddFeatureOverrideDto dto);

    Task<Dictionary<string, JsonElement>?> GetEffectiveFeaturesAsync(Guid ownerPlanId);
}
