namespace CravePlan.Application.DTOs.OwnerPanel;

public sealed class ActiveOwnerPlanSummaryDto
{
    public Guid Id { get; init; }

    public Guid PlanId { get; init; }

    public string PlanName { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTime? TrialEndsAt { get; init; }

    public DateTime StartedAt { get; init; }

    public int MaxRestaurants { get; init; }

    public int MaxMenusPerRestaurant { get; init; }
}