using System.ComponentModel.DataAnnotations;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/owners")]
public sealed class OwnersController : ControllerBase
{
    private readonly IOwnerService _ownerService;

    public OwnersController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OwnerDto>>> GetAll()
    {
        return Ok(await _ownerService.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OwnerDto>> GetById(Guid id)
    {
        var owner = await _ownerService.GetByIdAsync(id);
        return owner is null ? NotFound() : Ok(owner);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOwnerRequest request)
    {
        var owner = await _ownerService.CreateAsync(request.UserId);
        return CreatedAtAction(nameof(GetById), new { id = owner.Id }, owner);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await _ownerService.DeleteAsync(id) ? NoContent() : NotFound();
    }

    public sealed class CreateOwnerRequest
    {
        [Required]
        public string UserId { get; init; } = string.Empty;
    }
}