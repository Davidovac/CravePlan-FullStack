using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.OwnerPlans;

public sealed class AssignPlanDto
{
    [Required]
    public Guid PlanId { get; init; }
}