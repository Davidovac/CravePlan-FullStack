using CravePlan.Application.DTOs.Tags;

namespace CravePlan.Application.Interfaces;

public interface ITagService
{
    Task<IReadOnlyList<TagTypeDto>> GetTagTypesAsync();

    Task<IReadOnlyList<TagDto>> GetTagsByTypeAsync(Guid tagTypeId);
}
