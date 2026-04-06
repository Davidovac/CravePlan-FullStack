using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.DTOs.Tables;
using CravePlan.Application.DTOs.WorkSchedules;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantsController : ControllerBase
{
    private readonly IOwnerService _ownerService;
    private readonly IRestaurantService _restaurantService;
    private readonly ITableService _tableService;
    private readonly IWorkScheduleService _workScheduleService;

    public RestaurantsController(
        IRestaurantService restaurantService,
        IOwnerService ownerService,
        IWorkScheduleService workScheduleService,
        ITableService tableService)
    {
        _restaurantService = restaurantService;
        _ownerService = ownerService;
        _workScheduleService = workScheduleService;
        _tableService = tableService;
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

        var restaurant = await _restaurantService.CreateAsync(ownerId.Value, dto);
        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant);
    }

    [Authorize(Policy = "OwnerOnly")]
    [RequestSizeLimit(5_242_880)]
    [HttpPost("{id:guid}/images")]
    public async Task<IActionResult> UploadImage(Guid id, [FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new BadRequestException("An image file is required.");
        }

        var userId = ResolveCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Forbid();
        }

        var imageUrl = await _restaurantService.AddImageAsync(id, file, userId);
        return Ok(new { imageUrl });
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpDelete("{id:guid}/images")]
    public async Task<IActionResult> DeleteImage(Guid id, [FromBody] RemoveImageDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            throw new BadRequestException("ImageUrl is required.");
        }

        var userId = ResolveCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Forbid();
        }

        await _restaurantService.RemoveImageAsync(id, dto.ImageUrl, userId);
        return NoContent();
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

    [Authorize(Policy = "OwnerOnly")]
    [HttpGet("{id:guid}/tables")]
    public async Task<ActionResult<IReadOnlyList<TableDto>>> GetTables(Guid id)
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

        return Ok(await _tableService.GetByRestaurantIdAsync(id));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPut("{id:guid}/tables")]
    public async Task<ActionResult<IReadOnlyList<TableDto>>> SaveTables(Guid id, [FromBody] UpdateTableBatchDto dto)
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

        return Ok(await _tableService.SaveBatchAsync(id, dto));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpGet("{id:guid}/schedule")]
    public async Task<ActionResult<WorkScheduleDto>> GetSchedule(Guid id)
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

        var schedule = await _workScheduleService.GetByRestaurantIdAsync(id);
        return schedule is null ? NotFound() : Ok(schedule);
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPut("{id:guid}/schedule")]
    public async Task<ActionResult<WorkScheduleDto>> UpdateSchedule(Guid id, [FromBody] UpdateWorkScheduleDto dto)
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

        var updatedSchedule = await _workScheduleService.UpdateAsync(id, dto);
        return updatedSchedule is null ? NotFound() : Ok(updatedSchedule);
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
        var userId = ResolveCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var owner = _ownerService.GetByUserIdAsync(userId).GetAwaiter().GetResult();
        return owner?.Id;
    }

    private async Task<Guid?> ResolveCurrentOwnerIdAsync()
    {
        var userId = ResolveCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        var owner = await _ownerService.GetByUserIdAsync(userId);
        return owner?.Id;
    }

    private string? ResolveCurrentUserId()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    }
}