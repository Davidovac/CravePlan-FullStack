using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantsController : ControllerBase
{
    private readonly IOwnerService _ownerService;
    private readonly IRestaurantService _restaurantService;

    public RestaurantsController(IRestaurantService restaurantService, IOwnerService ownerService)
    {
        _restaurantService = restaurantService;
        _ownerService = ownerService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RestaurantSummaryDto>>> GetPublicList([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _restaurantService.GetPublicListAsync(page, pageSize));
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RestaurantDetailDto>> GetById(Guid id)
    {
        var restaurant = await _restaurantService.GetByIdAsync(id);
        if (restaurant is null || (!restaurant.IsPublished || restaurant.IsSuspended) && !CanAccessOwnerRestaurant(restaurant.OwnerId))
        {
            return NotFound();
        }

        return Ok(restaurant);
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<RestaurantDetailDto>>> GetMine()
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        return Ok(await _restaurantService.GetByOwnerIdAsync(ownerId.Value));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRestaurantDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        var (restaurant, error) = await _restaurantService.CreateAsync(ownerId.Value, dto);
        return error switch
        {
            CreateRestaurantError.OwnerNotFound => NotFound(new { errors = new[] { "Owner was not found." } }),
            CreateRestaurantError.NoActivePlan => UnprocessableEntity(new { errors = new[] { "Owner does not have an active plan." } }),
            CreateRestaurantError.RestaurantLimitReached => UnprocessableEntity(new { errors = new[] { "Restaurant limit reached for current plan. Upgrade to add more restaurants." } }),
            _ when restaurant is not null => CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RestaurantDetailDto>> Update(Guid id, [FromBody] UpdateRestaurantDto dto)
    {
        var restaurant = await _restaurantService.GetByIdAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        if (!await CanManageRestaurantAsync(restaurant.OwnerId))
        {
            return Forbid();
        }

        var updatedRestaurant = await _restaurantService.UpdateAsync(id, dto);
        return updatedRestaurant is null ? NotFound() : Ok(updatedRestaurant);
    }

    [Authorize]
    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> Publish(Guid id)
    {
        var restaurant = await _restaurantService.GetByIdAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        if (!await CanManageRestaurantAsync(restaurant.OwnerId))
        {
            return Forbid();
        }

        return await _restaurantService.PublishAsync(id) ? Ok(new { isPublished = true }) : NotFound();
    }

    [Authorize]
    [HttpPost("{id:guid}/unpublish")]
    public async Task<IActionResult> Unpublish(Guid id)
    {
        var restaurant = await _restaurantService.GetByIdAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        if (!await CanManageRestaurantAsync(restaurant.OwnerId))
        {
            return Forbid();
        }

        return await _restaurantService.UnpublishAsync(id) ? Ok(new { isPublished = false }) : NotFound();
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost("{id:guid}/suspend")]
    public async Task<IActionResult> Suspend(Guid id)
    {
        return await _restaurantService.SuspendAsync(id) ? Ok(new { isSuspended = true }) : NotFound();
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost("{id:guid}/unsuspend")]
    public async Task<IActionResult> Unsuspend(Guid id)
    {
        return await _restaurantService.UnsuspendAsync(id) ? Ok(new { isSuspended = false }) : NotFound();
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var restaurant = await _restaurantService.GetByIdAsync(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        if (!await CanManageRestaurantAsync(restaurant.OwnerId))
        {
            return Forbid();
        }

        return await _restaurantService.DeleteAsync(id) ? NoContent() : NotFound();
    }

    private bool CanAccessOwnerRestaurant(Guid ownerId)
    {
        if (User.IsInRole(RoleNames.Administrator))
        {
            return true;
        }

        if (!User.IsInRole(RoleNames.Owner))
        {
            return false;
        }

        return ResolveCurrentOwnerId() == ownerId;
    }

    private async Task<bool> CanManageRestaurantAsync(Guid ownerId)
    {
        if (User.IsInRole(RoleNames.Administrator))
        {
            return true;
        }

        if (!User.IsInRole(RoleNames.Owner))
        {
            return false;
        }

        var currentOwnerId = await ResolveCurrentOwnerIdAsync();
        return currentOwnerId == ownerId;
    }

    private Guid? ResolveCurrentOwnerId()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var owner = _ownerService.GetByUserIdAsync(userId).GetAwaiter().GetResult();
        return owner?.Id;
    }

    private async Task<Guid?> ResolveCurrentOwnerIdAsync()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var owner = await _ownerService.GetByUserIdAsync(userId);
        return owner?.Id;
    }
}