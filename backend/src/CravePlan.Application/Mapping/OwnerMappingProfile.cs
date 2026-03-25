using AutoMapper;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Domain.Entities;

namespace CravePlan.Application.Mapping;

public sealed class OwnerMappingProfile : Profile
{
    public OwnerMappingProfile()
    {
        CreateMap<Owner, OwnerDto>();
    }
}