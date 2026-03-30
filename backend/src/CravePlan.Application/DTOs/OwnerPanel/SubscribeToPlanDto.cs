using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.OwnerPanel;

public sealed class SubscribeToPlanDto
{
    [Required]
    public Guid PlanId { get; init; }
}