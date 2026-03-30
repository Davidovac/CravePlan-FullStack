using AutoMapper;
using CravePlan.Application.DTOs.Plans;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using NSubstitute;
using System.Text.Json;

namespace CravePlan.Application.Tests;

public sealed class PlanServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly IPlanRepository _planRepository = Substitute.For<IPlanRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public PlanServiceTests()
    {
        _unitOfWork.Plans.Returns(_planRepository);
    }

    [Fact]
    public async Task CreateAsync_ReturnsMappedPlan()
    {
        var service = CreateService();
        var dto = new CreatePlanDto
        {
            Name = "Pro",
            Description = "Pro plan",
            MaxRestaurants = 3,
            MaxMenusPerRestaurant = 4,
            Price = 1999,
            ReservationEnabled = true,
            TrialDays = 14,
            IsActive = true,
            Features = new Dictionary<string, JsonElement>(),
        };

        _planRepository.AddAsync(Arg.Any<Plan>())
            .Returns(call => call.Arg<Plan>());

        var result = await service.CreateAsync(dto);

        Assert.Equal("Pro", result.Name);
        Assert.Equal(3, result.MaxRestaurants);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task UpdateAsync_WhenPlanExists_UpdatesFields()
    {
        var existingPlan = new Plan("Starter", "Old", 1, 1, 100, true, 0, true);
        var service = CreateService();
        _planRepository.GetByIdAsync(existingPlan.Id).Returns(existingPlan);

        var result = await service.UpdateAsync(existingPlan.Id, new UpdatePlanDto
        {
            Name = "Updated",
            Description = "Updated description",
            MaxRestaurants = 5,
            MaxMenusPerRestaurant = 6,
            Price = 2999,
            ReservationEnabled = false,
            TrialDays = 7,
            IsActive = false,
        });

        Assert.NotNull(result);
        Assert.Equal("Updated", result!.Name);
        Assert.False(result.ReservationEnabled);
        await _planRepository.Received(1).UpdateAsync(existingPlan);
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task GetAllActiveAsync_ReturnsOnlyActivePlansInAscendingPriceOrder()
    {
        var service = CreateService();
        var activeHigh = new Plan("Empire Builder", "High", 7, 4, 11000, true, 30, true);
        var activeLow = new Plan("Origin", "Low", 1, 2, 3000, true, 7, true);
        var activeMid = new Plan("Rising Force", "Mid", 3, 3, 6000, true, 14, true);

        _planRepository.GetAllActiveAsync().Returns([activeLow, activeMid, activeHigh]);

        var result = await service.GetAllActiveAsync();

        Assert.Collection(result,
            plan => Assert.Equal("Origin", plan.Name),
            plan => Assert.Equal("Rising Force", plan.Name),
            plan => Assert.Equal("Empire Builder", plan.Name));
    }

    [Fact]
    public async Task GetAllActiveAsync_ReturnsEmptyCollection_WhenNoActivePlansExist()
    {
        var service = CreateService();
        _planRepository.GetAllActiveAsync().Returns([]);

        var result = await service.GetAllActiveAsync();

        Assert.Empty(result);
    }

    private PlanService CreateService()
    {
        return new PlanService(_unitOfWork, _mapper);
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PlanMappingProfile>();
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}