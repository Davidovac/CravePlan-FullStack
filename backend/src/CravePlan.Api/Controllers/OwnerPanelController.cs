using System.Security.Claims;
using CravePlan.Application.DTOs.OwnerPanel;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Authorize(Policy = "OwnerOnly")]
[Route("api/owner/panel")]
public sealed class OwnerPanelController : ControllerBase
{
    private readonly IOwnerPanelService _ownerPanelService;

    public OwnerPanelController(IOwnerPanelService ownerPanelService)
    {
        _ownerPanelService = ownerPanelService;
    }

    [HttpGet]
    public async Task<ActionResult<OwnerPanelStatusDto>> GetStatus()
    {
        return Ok(await _ownerPanelService.GetStatusAsync(GetCurrentUserId()));
    }

    [HttpPost("subscribe")]
    public async Task<ActionResult<ActiveOwnerPlanSummaryDto>> Subscribe([FromBody] SubscribeToPlanDto dto)
    {
        var result = await _ownerPanelService.SubscribeAsync(GetCurrentUserId(), dto);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    private string GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("Authenticated user id is missing.");
        }

        return userId;
    }
}