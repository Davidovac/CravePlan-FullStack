using CravePlan.Application.Interfaces;
using CravePlan.Application.DTOs.OwnerPlans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class OwnerPlansController : ControllerBase
{
    private readonly IOwnerPlanService _ownerPlanService;
    private readonly IOwnerService _ownerService;

    public OwnerPlansController(IOwnerPlanService ownerPlanService, IOwnerService ownerService)
    {
        _ownerPlanService = ownerPlanService;
        _ownerService = ownerService;
    }

    [Authorize]
    [HttpGet("owners/{ownerId:guid}/plans")]
    public async Task<IActionResult> GetByOwner(Guid ownerId)
    {
        if (!await CanAccessOwnerAsync(ownerId))
        {
            return Forbid();
        }

        return Ok(await _ownerPlanService.GetByOwnerIdAsync(ownerId));
    }

    [Authorize]
    [HttpGet("owners/{ownerId:guid}/plans/active")]
    public async Task<IActionResult> GetActive(Guid ownerId)
    {
        if (!await CanAccessOwnerAsync(ownerId))
        {
            return Forbid();
        }

        var ownerPlan = await _ownerPlanService.GetActiveByOwnerIdAsync(ownerId);
        return ownerPlan is null ? NotFound() : Ok(ownerPlan);
    }

    [Authorize]
    [HttpPost("owners/{ownerId:guid}/plans")]
    public async Task<IActionResult> Create(Guid ownerId, [FromBody] AssignPlanDto dto)
    {
        if (!await CanAccessOwnerAsync(ownerId))
        {
            return Forbid();
        }

        var ownerPlan = await _ownerPlanService.CreateAsync(ownerId, dto);
        return CreatedAtAction(nameof(GetActive), new { ownerId }, ownerPlan);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPut("owners/{ownerId:guid}/plans/{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid ownerId, Guid id)
    {
        var owner = await _ownerService.GetByIdAsync(ownerId);
        if (owner is null)
        {
            return NotFound();
        }

        return await _ownerPlanService.CancelAsync(id) ? NoContent() : NotFound();
    }

    [Authorize]
    [HttpGet("owner-plans/{id:guid}/features")]
    public async Task<IActionResult> GetEffectiveFeatures(Guid id)
    {
        if (!await CanAccessOwnerPlanAsync(id))
        {
            return Forbid();
        }

        var features = await _ownerPlanService.GetEffectiveFeaturesAsync(id);
        return features is null ? NotFound() : Ok(features);
    }

    private async Task<bool> CanAccessOwnerAsync(Guid ownerId)
    {
        if (User.IsInRole("Administrator"))
        {
            return true;
        }

        if (!User.IsInRole("Owner"))
        {
            return false;
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return false;
        }

        var owner = await _ownerService.GetByIdAsync(ownerId);
        return owner is not null && string.Equals(owner.UserId, userId, StringComparison.Ordinal);
    }

    private async Task<bool> CanAccessOwnerPlanAsync(Guid ownerPlanId)
    {
        if (User.IsInRole("Administrator"))
        {
            return true;
        }

        var ownerPlan = await _ownerPlanService.GetByIdAsync(ownerPlanId);
        if (ownerPlan is null)
        {
            return false;
        }

        return await CanAccessOwnerAsync(ownerPlan.OwnerId);
    }
}