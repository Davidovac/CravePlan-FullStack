using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.OwnerPlans;

public sealed class CreateOwnerPlanDto
{
    [Required]
    public Guid OwnerId { get; init; }

    [Required]
    public Guid PlanId { get; init; }

    public DateTime StartedAt { get; init; } = DateTime.UtcNow;

    public DateTime? ExpiresAt { get; init; }

    public DateTime? TrialEndsAt { get; init; }

    public bool AutoRenew { get; init; } = true;
}