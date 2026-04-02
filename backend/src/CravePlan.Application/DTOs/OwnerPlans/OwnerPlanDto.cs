using System.Text.Json;

namespace CravePlan.Application.DTOs.OwnerPlans;

public sealed class OwnerPlanDto
{
    public Guid Id { get; init; }

    public Guid OwnerId { get; init; }

    public Guid PlanId { get; init; }

    public string PlanName { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public DateTime StartedAt { get; init; }

    public DateTime? ExpiresAt { get; init; }

    public DateTime? TrialEndsAt { get; init; }

    public int MaxRestaurants { get; init; }

    public int MaxMenusPerRestaurant { get; init; }

    public bool ReservationEnabled { get; init; }

    public bool IsActive { get; init; }

    public bool IsCancelled { get; init; }

    public DateTime? CancelledAt { get; init; }

    public bool AutoRenew { get; init; }

    public Dictionary<string, JsonElement> FeaturesSnapshot { get; init; } = [];

    public Dictionary<string, JsonElement> FeaturesOverrides { get; init; } = [];
}