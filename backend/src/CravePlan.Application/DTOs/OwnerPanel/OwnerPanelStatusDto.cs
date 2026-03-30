namespace CravePlan.Application.DTOs.OwnerPanel;

public sealed class OwnerPanelStatusDto
{
    public bool HasActivePlan { get; init; }

    public ActiveOwnerPlanSummaryDto? ActivePlan { get; init; }
}