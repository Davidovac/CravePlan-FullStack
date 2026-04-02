using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Menus;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly IOwnerService _ownerService;

    public MenusController(IMenuService menuService, IOwnerService ownerService)
    {
        _menuService = menuService;
        _ownerService = ownerService;
    }

    [AllowAnonymous]
    [HttpGet("restaurants/{restaurantId:guid}/menus")]
    public async Task<ActionResult<IReadOnlyList<MenuDto>>> GetRestaurantMenus(Guid restaurantId)
    {
        return Ok(await _menuService.GetByRestaurantAsync(restaurantId, await ResolveCurrentOwnerIdAsync(), CanAccessUnpublishedMenus()));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPost("restaurants/{restaurantId:guid}/menus")]
    public async Task<ActionResult<MenuDto>> CreateMenu(Guid restaurantId, [FromBody] CreateMenuDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        var menu = await _menuService.CreateMenuAsync(restaurantId, dto, ownerId.Value);
        return Created($"/api/menus/{menu.Id}", menu);
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPatch("menus/{menuId:guid}")]
    public async Task<ActionResult<MenuDto>> UpdateMenu(Guid menuId, [FromBody] UpdateMenuDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        return Ok(await _menuService.UpdateMenuAsync(menuId, dto, ownerId.Value));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPost("menus/{menuId:guid}/sections")]
    public async Task<ActionResult<MenuSectionDto>> CreateSection(Guid menuId, [FromBody] CreateMenuSectionDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        var section = await _menuService.CreateMenuSectionAsync(menuId, dto, ownerId.Value);
        return Created($"/api/menu-sections/{section.Id}", section);
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPatch("menu-sections/{sectionId:guid}")]
    public async Task<ActionResult<MenuSectionDto>> UpdateSection(Guid sectionId, [FromBody] UpdateMenuSectionDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        return Ok(await _menuService.UpdateMenuSectionAsync(sectionId, dto, ownerId.Value));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpDelete("menu-sections/{sectionId:guid}")]
    public async Task<IActionResult> DeleteSection(Guid sectionId)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        await _menuService.DeleteSectionAsync(sectionId, ownerId.Value);
        return NoContent();
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPut("menus/{menuId:guid}/sections/reorder")]
    public async Task<ActionResult<IReadOnlyList<MenuSectionDto>>> ReorderSections(Guid menuId, [FromBody] ReorderSectionsDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        return Ok(await _menuService.ReorderMenuSectionsAsync(menuId, dto, ownerId.Value));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpPut("menu-sections/{sectionId:guid}/items")]
    public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> SaveItems(Guid sectionId, [FromBody] SaveMenuItemsDto dto)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        return Ok(await _menuService.SaveMenuItemsAsync(sectionId, dto, ownerId.Value));
    }

    [Authorize(Policy = "OwnerOnly")]
    [RequestSizeLimit(5_242_880)]
    [HttpPost("menus/{menuId:guid}/items/{menuItemId:guid}/images")]
    public async Task<ActionResult<DishImageAssignmentDto>> UploadDishImage(Guid menuId, Guid menuItemId, [FromForm] IFormFile? file)
    {
        if (file is null)
        {
            return BadRequest(new { detail = "An image file is required." });
        }

        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        var assignment = await _menuService.UploadDishImageAsync(menuId, menuItemId, file, ownerId.Value);
        return Created($"/api/menus/{menuId}/dish-images/{assignment.Id}", assignment);
    }

    [AllowAnonymous]
    [HttpGet("menus/{menuId:guid}/dish-images")]
    public async Task<ActionResult<IReadOnlyList<DishImageAssignmentDto>>> GetDishImages(Guid menuId)
    {
        return Ok(await _menuService.GetMenuDishImagesAsync(menuId, await ResolveCurrentOwnerIdAsync(), CanAccessUnpublishedMenus()));
    }

    [Authorize(Policy = "OwnerOnly")]
    [HttpDelete("menus/{menuId:guid}/dish-images/{assignmentId:guid}")]
    public async Task<IActionResult> DeleteDishImage(Guid menuId, Guid assignmentId)
    {
        var ownerId = await ResolveCurrentOwnerIdAsync();
        if (ownerId is null)
        {
            return Forbid();
        }

        await _menuService.RemoveDishImageAsync(menuId, assignmentId, ownerId.Value);
        return NoContent();
    }

    private bool CanAccessUnpublishedMenus()
    {
        return User.IsInRole(RoleNames.Administrator) || User.IsInRole(RoleNames.Owner);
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