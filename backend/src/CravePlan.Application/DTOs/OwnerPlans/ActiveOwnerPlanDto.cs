using System.Text.Json;

namespace CravePlan.Application.DTOs.OwnerPlans;

public sealed class ActiveOwnerPlanDto
{
    public OwnerPlanDto OwnerPlan { get; init; } = new();

    public Dictionary<string, JsonElement> EffectiveFeatures { get; init; } = [];
}