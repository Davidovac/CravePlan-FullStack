using CravePlan.Application.DTOs.OwnerPanel;

namespace CravePlan.Application.Interfaces;

public interface IOwnerPanelService
{
    Task<OwnerPanelStatusDto> GetStatusAsync(string userId);

    Task<ActiveOwnerPlanSummaryDto> SubscribeAsync(string userId, SubscribeToPlanDto dto);
}