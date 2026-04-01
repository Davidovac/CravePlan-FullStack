using AutoMapper;
using CravePlan.Application.DTOs.Tags;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class TagService : ITagService
{
    private readonly IUnitOfWork _unitOfWork;

    public TagService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TagTypeDto>> GetTagTypesAsync()
    {
        var tagTypes = await _unitOfWork.TagTypes.GetAllAsync();
        return tagTypes
            .OrderBy(tagType => tagType.Name)
            .Select(tagType => new TagTypeDto
            {
                Id = tagType.Id,
                Name = tagType.Name,
            })
            .ToArray();
    }

    public async Task<IReadOnlyList<TagDto>> GetTagsByTypeAsync(Guid tagTypeId)
    {
        var tagType = await _unitOfWork.TagTypes.GetByIdAsync(tagTypeId);
        if (tagType is null)
        {
            throw new NotFoundException($"Tag type with id '{tagTypeId}' was not found.");
        }

        var tags = await _unitOfWork.Tags.GetAllAsync();
        return tags
            .Where(tag => tag.TagTypeId == tagTypeId && tag.IsActive)
            .OrderBy(tag => tag.Name)
            .Select(tag => new TagDto
            {
                Id = tag.Id,
                TagTypeId = tag.TagTypeId,
                TagTypeName = tagType.Name,
                Name = tag.Name,
                Slug = tag.Slug,
                Icon = tag.Icon,
                IsActive = tag.IsActive,
                CreatedAt = tag.CreatedAt,
            })
            .ToArray();
    }
}
