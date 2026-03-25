using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.DTOs.Plans;
using CravePlan.Domain.Entities;

namespace CravePlan.Application.Mapping;

public sealed class PlanMappingProfile : Profile
{
    public PlanMappingProfile()
    {
        CreateMap<Plan, PlanDto>();
        CreateMap<OwnerPlan, OwnerPlanDto>();
    }
}