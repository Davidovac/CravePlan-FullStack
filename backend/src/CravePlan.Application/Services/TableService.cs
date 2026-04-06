using AutoMapper;
using CravePlan.Application.DTOs.Tables;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Enums;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class TableService : ITableService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public TableService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TableDto>> GetByRestaurantIdAsync(Guid restaurantId)
    {
        var tables = await _unitOfWork.Tables.GetByRestaurantIdAsync(restaurantId);
        return _mapper.Map<IReadOnlyList<TableDto>>(tables);
    }

    public async Task<IReadOnlyList<TableDto>> SaveBatchAsync(Guid restaurantId, UpdateTableBatchDto dto)
    {
        ValidateRequest(dto);

        var placement = ParsePlacement(dto.PlacedAt);
        var reservableFrom = dto.IsRegularTimes ? null : dto.ReservableFrom;
        var reservableTo = dto.IsRegularTimes ? null : dto.ReservableTo;

        if (dto.BatchIds is null || dto.BatchIds.Count == 0)
        {
            await CreateBatchInternalAsync(restaurantId, dto.TableCount, dto.MaxGuests, dto.MinGuests, placement, dto.SmokingArea, reservableFrom, reservableTo);
        }
        else
        {
            var requestedIds = dto.BatchIds.ToHashSet();
            if (requestedIds.Count != dto.BatchIds.Count)
            {
                throw new BadRequestException("BatchIds must not contain duplicates.");
            }

            var restaurantTables = await _unitOfWork.Tables.GetByRestaurantIdAsync(restaurantId);
            var existingBatch = restaurantTables
                .Where(table => requestedIds.Contains(table.Id))
                .OrderBy(table => ParseCodeSuffix(table.Code))
                .ToArray();

            if (existingBatch.Length != requestedIds.Count)
            {
                throw new NotFoundException("One or more table ids were not found for this restaurant.");
            }

            if (existingBatch.Any(table => table.PlacedAt != placement))
            {
                foreach (var table in existingBatch)
                {
                    await _unitOfWork.Tables.DeleteAsync(table.Id);
                }

                await CreateBatchInternalAsync(restaurantId, dto.TableCount, dto.MaxGuests, dto.MinGuests, placement, dto.SmokingArea, reservableFrom, reservableTo);
            }
            else
            {
                await ReconcileCountAsync(restaurantId, existingBatch, dto.TableCount, dto.MaxGuests, dto.MinGuests, placement, dto.SmokingArea, reservableFrom, reservableTo);
            }
        }

        await _unitOfWork.CommitAsync();

        var updatedTables = await _unitOfWork.Tables.GetByRestaurantIdAsync(restaurantId);
        return _mapper.Map<IReadOnlyList<TableDto>>(updatedTables);
    }

    private static void ValidateRequest(UpdateTableBatchDto dto)
    {
        if (dto.TableCount < 1)
        {
            throw new BadRequestException("TableCount must be at least 1.");
        }

        if (dto.MaxGuests < 1)
        {
            throw new BadRequestException("MaxGuests must be at least 1.");
        }

        if (dto.MinGuests.HasValue && (dto.MinGuests.Value <= 0 || dto.MinGuests.Value > dto.MaxGuests))
        {
            throw new BadRequestException("MinGuests must be greater than 0 and less than or equal to MaxGuests.");
        }

        if (dto.BatchIds is { Count: 0 })
        {
            throw new BadRequestException("BatchIds must be omitted or contain at least one id.");
        }

        if (!dto.IsRegularTimes)
        {
            if (!dto.ReservableFrom.HasValue || !dto.ReservableTo.HasValue)
            {
                throw new BadRequestException("Custom reservable times require both ReservableFrom and ReservableTo.");
            }

            if (dto.ReservableFrom.Value >= dto.ReservableTo.Value)
            {
                throw new BadRequestException("ReservableFrom must be before ReservableTo.");
            }
        }
    }

    private static TablePlacement ParsePlacement(int value)
    {
        if (!Enum.IsDefined(typeof(TablePlacement), value))
        {
            throw new BadRequestException("PlacedAt must be a valid table placement.");
        }

        return (TablePlacement)value;
    }

    private async Task CreateBatchInternalAsync(
        Guid restaurantId,
        int tableCount,
        int maxGuests,
        int? minGuests,
        TablePlacement placement,
        bool smokingArea,
        TimeOnly? reservableFrom,
        TimeOnly? reservableTo)
    {
        var nextSequence = await GetNextSequenceNumberAsync(restaurantId, placement);

        for (var index = 0; index < tableCount; index++)
        {
            var table = new Table(
                restaurantId,
                maxGuests,
                minGuests,
                placement,
                smokingArea,
                GenerateCode(placement, nextSequence + index),
                reservableFrom,
                reservableTo);

            await _unitOfWork.Tables.AddAsync(table);
        }
    }

    private async Task ReconcileCountAsync(
        Guid restaurantId,
        IReadOnlyList<Table> existingBatch,
        int targetCount,
        int maxGuests,
        int? minGuests,
        TablePlacement placement,
        bool smokingArea,
        TimeOnly? reservableFrom,
        TimeOnly? reservableTo)
    {
        var orderedBatch = existingBatch
            .OrderBy(table => ParseCodeSuffix(table.Code))
            .ToArray();

        if (targetCount < orderedBatch.Length)
        {
            var tablesToDelete = orderedBatch
                .OrderByDescending(table => ParseCodeSuffix(table.Code))
                .Take(orderedBatch.Length - targetCount)
                .ToArray();

            foreach (var table in tablesToDelete)
            {
                await _unitOfWork.Tables.DeleteAsync(table.Id);
            }

            orderedBatch = orderedBatch
                .Where(table => tablesToDelete.All(candidate => candidate.Id != table.Id))
                .ToArray();
        }

        foreach (var table in orderedBatch)
        {
            table.Update(maxGuests, minGuests, placement, smokingArea, reservableFrom, reservableTo);
            await _unitOfWork.Tables.UpdateAsync(table);
        }

        if (targetCount > orderedBatch.Length)
        {
            await CreateBatchInternalAsync(
                restaurantId,
                targetCount - orderedBatch.Length,
                maxGuests,
                minGuests,
                placement,
                smokingArea,
                reservableFrom,
                reservableTo);
        }
    }

    private async Task<int> GetNextSequenceNumberAsync(Guid restaurantId, TablePlacement placement)
    {
        var tables = await _unitOfWork.Tables.GetByRestaurantAndPlacementAsync(restaurantId, placement);
        return tables.Count == 0
            ? 1
            : tables.Max(table => ParseCodeSuffix(table.Code)) + 1;
    }

    private static string GenerateCode(TablePlacement placement, int sequenceNumber)
    {
        return $"{(int)placement}-{sequenceNumber:D2}";
    }

    private static int ParseCodeSuffix(string code)
    {
        var separatorIndex = code.LastIndexOf('-');
        if (separatorIndex < 0)
        {
            return 0;
        }

        return int.TryParse(code[(separatorIndex + 1)..], out var sequenceNumber)
            ? sequenceNumber
            : 0;
    }
}