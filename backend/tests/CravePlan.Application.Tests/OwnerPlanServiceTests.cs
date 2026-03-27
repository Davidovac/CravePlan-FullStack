using AutoMapper;
using CravePlan.Application.DTOs.OwnerPlans;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NSubstitute;
using System.Text.Json;

namespace CravePlan.Application.Tests;

public sealed class OwnerPlanServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly IOwnerPlanRepository _ownerPlanRepository = Substitute.For<IOwnerPlanRepository>();
    private readonly IOwnerRepository _ownerRepository = Substitute.For<IOwnerRepository>();
    private readonly IPlanRepository _planRepository = Substitute.For<IPlanRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public OwnerPlanServiceTests()
    {
        _unitOfWork.OwnerPlans.Returns(_ownerPlanRepository);
        _unitOfWork.Owners.Returns(_ownerRepository);
        _unitOfWork.Plans.Returns(_planRepository);
    }

    [Fact]
    public async Task CreateAsync_WhenActivePlanExists_ThrowsConflictException()
    {
        var ownerId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        var service = CreateService();
        _ownerRepository.GetByIdAsync(ownerId).Returns(new Owner("user-1"));
        _planRepository.GetByIdAsync(planId).Returns(new Plan("Pro", "Plan", 2, 3, 100, true, 7, true));
        _ownerPlanRepository.GetActiveByOwnerIdAsync(ownerId)
            .Returns(new OwnerPlan(ownerId, planId, DateTime.UtcNow, null, null, 2, 3, true, true, new Dictionary<string, JsonElement>()));

        var action = () => service.CreateAsync(ownerId, new AssignPlanDto { PlanId = planId });

        await Assert.ThrowsAsync<ConflictException>(action);
    }

    [Fact]
    public async Task GetEffectiveFeaturesAsync_MergesOverridesOverSnapshot()
    {
        var ownerId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        var ownerPlan = new OwnerPlan(
            ownerId,
            planId,
            DateTime.UtcNow,
            null,
            null,
            2,
            3,
            true,
            true,
            new Dictionary<string, JsonElement>
            {
                ["reservationsEnabled"] = JsonSerializer.SerializeToElement(true),
                ["maxTables"] = JsonSerializer.SerializeToElement(10),
            },
            new Dictionary<string, JsonElement>
            {
                ["maxTables"] = JsonSerializer.SerializeToElement(20),
            });

        var service = CreateService();
        _ownerPlanRepository.GetByIdAsync(ownerPlan.Id).Returns(ownerPlan);

        var result = await service.GetEffectiveFeaturesAsync(ownerPlan.Id);

        Assert.NotNull(result);
        Assert.True(result!["reservationsEnabled"].GetBoolean());
        Assert.Equal(20, result["maxTables"].GetInt32());
    }

    private OwnerPlanService CreateService()
    {
        return new OwnerPlanService(_unitOfWork, _mapper);
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(PlanMappingProfile).Assembly);
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}