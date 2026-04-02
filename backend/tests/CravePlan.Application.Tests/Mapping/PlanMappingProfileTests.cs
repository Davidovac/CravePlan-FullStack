using System.Reflection;
using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.Mapping;
using CravePlan.Domain.Entities;

namespace CravePlan.Application.Tests.Mapping;

public sealed class PlanMappingProfileTests
{
    private readonly IMapper _mapper = CreateMapper();

    [Fact]
    public void OwnerPlanMapping_MapsPlanNameFromNavigationProperty()
    {
        var ownerPlan = new OwnerPlan(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, null, null, 2, 3, true, true, null);
        var plan = new Plan("Professional", "Plan", 2, 3, 100, true, 7, true);

        typeof(OwnerPlan)
            .GetProperty(nameof(OwnerPlan.Plan), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(ownerPlan, plan);

        var result = _mapper.Map<OwnerPlanDto>(ownerPlan);

        Assert.Equal("Professional", result.PlanName);
    }

    [Fact]
    public void OwnerPlanMapping_UsesFallbackWhenPlanIsMissing()
    {
        var ownerPlan = new OwnerPlan(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, null, null, 2, 3, true, true, null);

        var result = _mapper.Map<OwnerPlanDto>(ownerPlan);

        Assert.Equal("Unknown Plan", result.PlanName);
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddMaps(typeof(PlanMappingProfile).Assembly), Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        return config.CreateMapper();
    }
}