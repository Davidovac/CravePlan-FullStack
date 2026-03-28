using CravePlan.Application.DTOs.Admin;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/admin")]
public sealed class AdminController : ControllerBase
{
    private readonly IAdminUserService _adminUserService;
    private readonly IOwnerPlanService _ownerPlanService;
    private readonly IOwnerService _ownerService;
    private readonly IUserService _userService;

    public AdminController(IAdminUserService adminUserService, IOwnerService ownerService, IOwnerPlanService ownerPlanService, IUserService userService)
    {
        _adminUserService = adminUserService;
        _ownerService = ownerService;
        _ownerPlanService = ownerPlanService;
        _userService = userService;
    }

    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetUsers(
        [FromQuery] string? query = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _adminUserService.GetAllAsync(new UserSearchQueryDto { Query = query, Page = page, PageSize = pageSize }));
    }

    [HttpGet("users/{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(string id)
    {
        return Ok(await _adminUserService.GetByIdAsync(id));
    }

    [HttpPost("users")]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserInviteDto dto)
    {
        var user = await _adminUserService.CreateInviteAsync(dto);
        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
    }

    [HttpPut("users/{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(string id, [FromBody] UpdateUserDto dto)
    {
        return Ok(await _adminUserService.UpdateAsync(id, dto));
    }

    [HttpPost("users/{id}/activate")]
    public async Task<IActionResult> ActivateUser(string id)
    {
        await _adminUserService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPost("users/{id}/deactivate")]
    public async Task<IActionResult> DeactivateUser(string id)
    {
        await _adminUserService.DeactivateAsync(id);
        return Ok(new { isDeactivated = true });
    }

    [HttpPost("users/{id}/demote")]
    public async Task<IActionResult> DemoteToUser(string id)
    {
        await _adminUserService.DemoteToUserAsync(id);
        return NoContent();
    }

    [HttpPost("users/{id}/promote-owner")]
    public async Task<IActionResult> PromoteToOwner(string id)
    {
        var owner = await _adminUserService.PromoteToOwnerAsync(id);
        return CreatedAtAction(nameof(GetOwnerById), new { ownerId = owner.Id }, owner);
    }

    [HttpGet("owners")]
    public async Task<ActionResult<IReadOnlyList<AdminOwnerDto>>> GetOwners()
    {
        var owners = await _ownerService.GetAllAsync();
        var results = new List<AdminOwnerDto>(owners.Count);
        foreach (var owner in owners)
        {
            results.Add(await BuildOwnerDtoAsync(owner));
        }

        return Ok(results);
    }

    [HttpGet("owners/{ownerId:guid}")]
    public async Task<ActionResult<AdminOwnerDto>> GetOwnerById(Guid ownerId)
    {
        var owner = await _ownerService.GetByIdAsync(ownerId)
            ?? throw new NotFoundException($"Owner with id '{ownerId}' was not found.");

        return Ok(await BuildOwnerDtoAsync(owner));
    }

    [HttpPost("owners/{ownerId:guid}/plans")]
    public async Task<ActionResult<OwnerPlanDto>> AssignPlan(Guid ownerId, [FromBody] AssignPlanDto dto)
    {
        var ownerPlan = await _ownerPlanService.CreateAsync(ownerId, dto);
        return CreatedAtAction(nameof(GetOwnerById), new { ownerId }, ownerPlan);
    }

    [HttpPost("owners/{ownerId:guid}/plans/{ownerPlanId:guid}/cancel")]
    public async Task<IActionResult> CancelPlan(Guid ownerId, Guid ownerPlanId)
    {
        var owner = await _ownerService.GetByIdAsync(ownerId)
            ?? throw new NotFoundException($"Owner with id '{ownerId}' was not found.");

        _ = owner;

        var cancelled = await _ownerPlanService.CancelAsync(ownerPlanId);
        if (!cancelled)
        {
            throw new NotFoundException($"Owner plan with id '{ownerPlanId}' was not found.");
        }

        return Ok(new { isCancelled = true });
    }

    [HttpPost("owners/{ownerId:guid}/plans/{ownerPlanId:guid}/feature-overrides")]
    public async Task<ActionResult<OwnerPlanDto>> AddFeatureOverride(Guid ownerId, Guid ownerPlanId, [FromBody] AddFeatureOverrideDto dto)
    {
        var owner = await _ownerService.GetByIdAsync(ownerId)
            ?? throw new NotFoundException($"Owner with id '{ownerId}' was not found.");

        _ = owner;

        return Ok(await _ownerPlanService.AddFeatureOverrideAsync(ownerPlanId, dto));
    }

    private async Task<AdminOwnerDto> BuildOwnerDtoAsync(Application.DTOs.Owners.OwnerDto owner)
    {
        var user = await _userService.GetByIdAsync(owner.UserId)
            ?? throw new NotFoundException($"User '{owner.UserId}' was not found.");

        var planHistory = await _ownerPlanService.GetByOwnerIdAsync(owner.Id);
        var activePlan = await _ownerPlanService.GetActiveByOwnerIdAsync(owner.Id);

        return new AdminOwnerDto
        {
            Id = owner.Id,
            UserId = owner.UserId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            ActivePlan = activePlan,
            PlanHistory = planHistory,
            CreatedAt = owner.CreatedAt,
        };
    }
}