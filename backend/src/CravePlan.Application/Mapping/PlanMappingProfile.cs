using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.DTOs.Plans;
using CravePlan.Domain.Entities;

namespace CravePlan.Application.Mapping;

public sealed class PlanMappingProfile : Profile
{
    private const string UnknownPlanName = "Unknown Plan";

    public PlanMappingProfile()
    {
        CreateMap<Plan, PlanDto>();
        CreateMap<OwnerPlan, OwnerPlanDto>()
            .ForMember(destination => destination.PlanName, options => options.MapFrom(source => source.Plan != null ? source.Plan.Name : UnknownPlanName));
    }
}