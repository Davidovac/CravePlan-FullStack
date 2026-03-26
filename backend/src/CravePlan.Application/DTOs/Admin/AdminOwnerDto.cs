using CravePlan.Application.DTOs.OwnerPlans;

namespace CravePlan.Application.DTOs.Admin;

public sealed class AdminOwnerDto
{
    public Guid Id { get; init; }

    public string UserId { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public OwnerPlanDto? ActivePlan { get; init; }

    public IReadOnlyList<OwnerPlanDto> PlanHistory { get; init; } = [];

    public DateTime CreatedAt { get; init; }
}