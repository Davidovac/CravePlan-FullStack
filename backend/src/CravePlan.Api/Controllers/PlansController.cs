using CravePlan.Application.DTOs.Plans;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/plans")]
public sealed class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PlanDto>>> GetAll()
    {
        return Ok(await _planService.GetAllAsync());
    }

    [AllowAnonymous]
    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<PlanDto>>> GetAllActive()
    {
        return Ok(await _planService.GetAllActiveAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PlanDto>> GetById(Guid id)
    {
        var plan = await _planService.GetByIdAsync(id);
        return plan is null ? NotFound() : Ok(plan);
    }

    [HttpPost]
    public async Task<ActionResult<PlanDto>> Create([FromBody] CreatePlanDto dto)
    {
        var plan = await _planService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = plan.Id }, plan);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PlanDto>> Update(Guid id, [FromBody] UpdatePlanDto dto)
    {
        var plan = await _planService.UpdateAsync(id, dto);
        return plan is null ? NotFound() : Ok(plan);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return await _planService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}