using AutoMapper;
using CravePlan.Application.DTOs.Tables;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Mapping;
using CravePlan.Application.Services;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Enums;
using CravePlan.Domain.Interfaces;
using NSubstitute;

namespace CravePlan.Application.Tests;

public sealed class TableServiceTests
{
    private readonly IMapper _mapper = CreateMapper();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ITableRepository _tableRepository = Substitute.For<ITableRepository>();
    private readonly Guid _restaurantId = Guid.NewGuid();
    private readonly List<Table> _storedTables = [];

    public TableServiceTests()
    {
        _unitOfWork.Tables.Returns(_tableRepository);
        _tableRepository.GetByRestaurantIdAsync(_restaurantId)
            .Returns(_ => _storedTables.Where(table => table.RestaurantId == _restaurantId).OrderBy(table => table.Code).ToArray());
        _tableRepository.GetByRestaurantAndPlacementAsync(_restaurantId, Arg.Any<TablePlacement>())
            .Returns(callInfo => _storedTables
                .Where(table => table.RestaurantId == _restaurantId && table.PlacedAt == callInfo.ArgAt<TablePlacement>(1))
                .OrderBy(table => table.Code)
                .ToArray());
        _tableRepository.AddAsync(Arg.Any<Table>())
            .Returns(callInfo =>
            {
                var table = callInfo.Arg<Table>();
                _storedTables.Add(table);
                return table;
            });
        _tableRepository.DeleteAsync(Arg.Any<Guid>())
            .Returns(callInfo =>
            {
                var tableId = callInfo.Arg<Guid>();
                _storedTables.RemoveAll(table => table.Id == tableId);
                return Task.CompletedTask;
            });
        _tableRepository.UpdateAsync(Arg.Any<Table>())
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task SaveBatchAsync_CreateMode_AddsRequestedCountWithGeneratedCodes()
    {
        var service = CreateService();

        var result = await service.SaveBatchAsync(_restaurantId, new UpdateTableBatchDto
        {
            TableCount = 3,
            PlacedAt = (int)TablePlacement.Terrace,
            MaxGuests = 8,
            MinGuests = 6,
            SmokingArea = true,
            IsRegularTimes = false,
            ReservableFrom = new TimeOnly(16, 0),
            ReservableTo = new TimeOnly(22, 0),
        });

        Assert.Equal(["2-01", "2-02", "2-03"], result.Select(table => table.Code).ToArray());
        Assert.All(result, table =>
        {
            Assert.Equal(8, table.MaxGuests);
            Assert.Equal(6, table.MinGuests);
            Assert.True(table.SmokingArea);
            Assert.Equal("16:00:00", table.ReservableFrom);
            Assert.Equal("22:00:00", table.ReservableTo);
        });
        await _unitOfWork.Received(1).CommitAsync();
    }

    [Fact]
    public async Task SaveBatchAsync_EditModeCountUp_UpdatesExistingAndAddsContinuationCodes()
    {
        SeedBatch(TablePlacement.Terrace, 2, 4, null, false, null, null);
        var service = CreateService();
        var existingIds = _storedTables.Select(table => table.Id).ToArray();

        var result = await service.SaveBatchAsync(_restaurantId, new UpdateTableBatchDto
        {
            BatchIds = existingIds,
            TableCount = 4,
            PlacedAt = (int)TablePlacement.Terrace,
            MaxGuests = 6,
            MinGuests = 5,
            SmokingArea = true,
            IsRegularTimes = false,
            ReservableFrom = new TimeOnly(17, 0),
            ReservableTo = new TimeOnly(23, 0),
        });

        Assert.Equal(["2-01", "2-02", "2-03", "2-04"], result.Select(table => table.Code).ToArray());
        Assert.All(result, table =>
        {
            Assert.Equal(6, table.MaxGuests);
            Assert.Equal(5, table.MinGuests);
            Assert.True(table.SmokingArea);
            Assert.Equal("17:00:00", table.ReservableFrom);
            Assert.Equal("23:00:00", table.ReservableTo);
        });
    }

    [Fact]
    public async Task SaveBatchAsync_EditModeCountDown_DeletesHighestSequenceRecordsFirst()
    {
        SeedBatch(TablePlacement.Patio, 3, 4, null, false, null, null);
        var service = CreateService();
        var existingIds = _storedTables.Select(table => table.Id).ToArray();

        var result = await service.SaveBatchAsync(_restaurantId, new UpdateTableBatchDto
        {
            BatchIds = existingIds,
            TableCount = 2,
            PlacedAt = (int)TablePlacement.Patio,
            MaxGuests = 4,
            MinGuests = null,
            SmokingArea = false,
            IsRegularTimes = true,
        });

        Assert.Equal(["3-01", "3-02"], result.Select(table => table.Code).ToArray());
        Assert.DoesNotContain(_storedTables, table => table.Code == "3-03");
    }

    [Fact]
    public async Task SaveBatchAsync_WhenPlacementChanges_RecreatesBatchUnderNewPlacement()
    {
        SeedBatch(TablePlacement.Terrace, 2, 4, null, false, null, null);
        var service = CreateService();
        var existingIds = _storedTables.Select(table => table.Id).ToArray();

        var result = await service.SaveBatchAsync(_restaurantId, new UpdateTableBatchDto
        {
            BatchIds = existingIds,
            TableCount = 2,
            PlacedAt = (int)TablePlacement.Patio,
            MaxGuests = 8,
            MinGuests = 6,
            SmokingArea = true,
            IsRegularTimes = false,
            ReservableFrom = new TimeOnly(18, 0),
            ReservableTo = new TimeOnly(23, 30),
        });

        Assert.Equal(["3-01", "3-02"], result.Select(table => table.Code).ToArray());
        Assert.All(result, table => Assert.Equal((int)TablePlacement.Patio, table.PlacedAt));
        Assert.DoesNotContain(_storedTables, table => table.Code.StartsWith("2-", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SaveBatchAsync_WhenPlacementAlreadyHasRows_StartsAtMaxSequencePlusOne()
    {
        SeedBatch(TablePlacement.Terrace, 2, 4, null, false, null, null);
        _storedTables.Add(new Table(_restaurantId, 2, null, TablePlacement.Terrace, false, "2-09", null, null));
        var service = CreateService();

        var result = await service.SaveBatchAsync(_restaurantId, new UpdateTableBatchDto
        {
            TableCount = 2,
            PlacedAt = (int)TablePlacement.Terrace,
            MaxGuests = 2,
            MinGuests = null,
            SmokingArea = false,
            IsRegularTimes = true,
        });

        Assert.Contains(result, table => table.Code == "2-10");
        Assert.Contains(result, table => table.Code == "2-11");
    }

    private ITableService CreateService()
    {
        return new TableService(_unitOfWork, _mapper);
    }

    private void SeedBatch(
        TablePlacement placement,
        int count,
        int maxGuests,
        int? minGuests,
        bool smokingArea,
        TimeOnly? reservableFrom,
        TimeOnly? reservableTo)
    {
        var sequenceBase = _storedTables.Count(table => table.PlacedAt == placement);

        for (var index = 0; index < count; index++)
        {
            _storedTables.Add(new Table(
                _restaurantId,
                maxGuests,
                minGuests,
                placement,
                smokingArea,
                $"{(int)placement}-{sequenceBase + index + 1:D2}",
                reservableFrom,
                reservableTo));
        }
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RestaurantMappingProfile>();
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        return config.CreateMapper();
    }
}