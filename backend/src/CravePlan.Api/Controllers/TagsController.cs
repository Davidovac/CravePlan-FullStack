using CravePlan.Application.DTOs.Tags;
using CravePlan.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CravePlan.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class TagsController : ControllerBase
{
    private readonly ITagService _tagService;

    public TagsController(ITagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet("tag-types")]
    public async Task<ActionResult<IReadOnlyList<TagTypeDto>>> GetTagTypes()
    {
        return Ok(await _tagService.GetTagTypesAsync());
    }

    [HttpGet("tags/by-type/{tagTypeId:guid}")]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> GetTagsByType(Guid tagTypeId)
    {
        return Ok(await _tagService.GetTagsByTypeAsync(tagTypeId));
    }
}
