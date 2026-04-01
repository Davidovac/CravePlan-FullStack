using AutoMapper;
using CravePlan.Application.DTOs.Tags;
using CravePlan.Domain.Entities;

namespace CravePlan.Application.Mapping;

public sealed class TagMappingProfile : Profile
{
    public TagMappingProfile()
    {
        CreateMap<TagType, TagTypeDto>();

        CreateMap<Tag, TagDto>()
            .ForMember(destination => destination.TagTypeName, options => options.MapFrom(source => source.TagType.Name));
    }
}
