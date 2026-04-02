using System.Text.Json;
using CravePlan.Domain.Exceptions;

namespace CravePlan.Domain.Entities;

public sealed class OwnerPlan
{
    private OwnerPlan()
    {
    }

    public OwnerPlan(
        Guid ownerId,
        Guid planId,
        DateTime startedAt,
        DateTime? expiresAt,
        DateTime? trialEndsAt,
        int maxRestaurants,
        int maxMenusPerRestaurant,
        bool reservationEnabled,
        bool autoRenew,
        Dictionary<string, JsonElement>? featuresSnapshot,
        Dictionary<string, JsonElement>? featuresOverrides = null)
    {
        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException("OwnerId is required.", nameof(ownerId));
        }

        if (planId == Guid.Empty)
        {
            throw new ArgumentException("PlanId is required.", nameof(planId));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxRestaurants);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxMenusPerRestaurant);

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        PlanId = planId;
        CreatedAt = DateTime.UtcNow;
        StartedAt = startedAt;
        ExpiresAt = expiresAt;
        TrialEndsAt = trialEndsAt;
        MaxRestaurants = maxRestaurants;
        MaxMenusPerRestaurant = maxMenusPerRestaurant;
        ReservationEnabled = reservationEnabled;
        IsActive = true;
        AutoRenew = autoRenew;
        FeaturesSnapshot = featuresSnapshot is null ? [] : new Dictionary<string, JsonElement>(featuresSnapshot);
        FeaturesOverrides = featuresOverrides is null ? [] : new Dictionary<string, JsonElement>(featuresOverrides);
    }

    public Guid Id { get; private set; }

    public Guid OwnerId { get; private set; }

    public Guid PlanId { get; private set; }

    public Plan? Plan { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime StartedAt { get; private set; }

    public DateTime? ExpiresAt { get; private set; }

    public DateTime? TrialEndsAt { get; private set; }

    public int MaxRestaurants { get; private set; }

    public int MaxMenusPerRestaurant { get; private set; }

    public bool ReservationEnabled { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsCancelled { get; private set; }

    public DateTime? CancelledAt { get; private set; }

    public bool AutoRenew { get; private set; }

    public Dictionary<string, JsonElement> FeaturesSnapshot { get; private set; } = [];

    public Dictionary<string, JsonElement> FeaturesOverrides { get; private set; } = [];

    public Dictionary<string, JsonElement> GetEffectiveFeatures()
    {
        var effectiveFeatures = new Dictionary<string, JsonElement>(FeaturesSnapshot);
        foreach (var pair in FeaturesOverrides)
        {
            effectiveFeatures[pair.Key] = pair.Value;
        }

        return effectiveFeatures;
    }

    public void AddFeatureOverride(string key, JsonElement value, IReadOnlyDictionary<string, JsonElement> planFeatures)
    {
        if (!planFeatures.ContainsKey(key))
        {
            throw new BusinessRuleViolationException($"Feature key '{key}' is not valid for the assigned plan.");
        }

        FeaturesOverrides[key] = value;
    }

    public void Cancel()
    {
        IsCancelled = true;
        IsActive = false;
        CancelledAt = DateTime.UtcNow;
    }
}