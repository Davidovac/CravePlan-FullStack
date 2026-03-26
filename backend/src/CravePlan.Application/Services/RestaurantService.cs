using AutoMapper;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;
using NetTopologySuite.Geometries;

namespace CravePlan.Application.Services;

public sealed class RestaurantService : IRestaurantService
{
    private readonly IMapper _mapper;
    private readonly IOwnerService _ownerService;
    private readonly IOwnerPlanService _ownerPlanService;
    private readonly IUnitOfWork _unitOfWork;

    public RestaurantService(IUnitOfWork unitOfWork, IOwnerService ownerService, IOwnerPlanService ownerPlanService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _ownerService = ownerService;
        _ownerPlanService = ownerPlanService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<RestaurantSummaryDto>> GetPublicListAsync(int page, int pageSize)
    {
        var restaurants = await _unitOfWork.Restaurants.GetPublicListAsync(page, pageSize);
        return restaurants.Select(_mapper.Map<RestaurantSummaryDto>).ToArray();
    }

    public async Task<RestaurantDetailDto?> GetByIdAsync(Guid id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        return restaurant is null ? null : _mapper.Map<RestaurantDetailDto>(restaurant);
    }

    public async Task<IReadOnlyList<RestaurantDetailDto>> GetByOwnerIdAsync(Guid ownerId)
    {
        var restaurants = await _unitOfWork.Restaurants.GetAllAsync();
        return restaurants
            .Where(restaurant => restaurant.OwnerId == ownerId)
            .Select(_mapper.Map<RestaurantDetailDto>)
            .ToArray();
    }

    public async Task<RestaurantDetailDto> CreateAsync(Guid ownerId, CreateRestaurantDto dto)
    {
        var owner = await _ownerService.GetByIdAsync(ownerId);
        if (owner is null)
        {
            throw new NotFoundException($"Owner with id '{ownerId}' was not found.");
        }

        var activePlan = await _ownerPlanService.GetActiveByOwnerIdAsync(ownerId);
        if (activePlan is null)
        {
            throw new BusinessRuleViolationException("Owner does not have an active plan.");
        }

        var currentRestaurantCount = await _unitOfWork.Restaurants.CountByOwnerIdAsync(ownerId);
        if (currentRestaurantCount >= activePlan.MaxRestaurants)
        {
            throw new BusinessRuleViolationException("Restaurant limit reached for current plan. Upgrade to add more restaurants.");
        }

        var restaurant = new Restaurant(
            ownerId,
            dto.Name,
            dto.PhoneNumber,
            dto.Description,
            new Address(dto.Address.StreetAndNumber, dto.Address.City, dto.Address.PostalCode, dto.Address.FormattedAddress),
            CreatePoint(dto.Coordinates),
            dto.Website,
            dto.Email,
            dto.Images,
            dto.Thumbnail,
            dto.ReservationEnabled);

        var createdRestaurant = await _unitOfWork.Restaurants.AddAsync(restaurant);
        await _unitOfWork.CommitAsync();
        return _mapper.Map<RestaurantDetailDto>(createdRestaurant);
    }

    public async Task<RestaurantDetailDto?> UpdateAsync(Guid id, UpdateRestaurantDto dto)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return null;
        }

        restaurant.Update(
            dto.Name,
            dto.PhoneNumber,
            dto.Description,
            new Address(dto.Address.StreetAndNumber, dto.Address.City, dto.Address.PostalCode, dto.Address.FormattedAddress),
            CreatePoint(dto.Coordinates),
            dto.Website,
            dto.Email,
            dto.Images,
            dto.Thumbnail,
            dto.ReservationEnabled);

        await _unitOfWork.Restaurants.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync();
        return _mapper.Map<RestaurantDetailDto>(restaurant);
    }

    public async Task<bool> PublishAsync(Guid id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        restaurant.Publish();
        await _unitOfWork.Restaurants.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<bool> UnpublishAsync(Guid id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        restaurant.Unpublish();
        await _unitOfWork.Restaurants.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<bool> SuspendAsync(Guid id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        restaurant.Suspend();
        await _unitOfWork.Restaurants.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<bool> UnsuspendAsync(Guid id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        restaurant.Unsuspend();
        await _unitOfWork.Restaurants.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        await _unitOfWork.Restaurants.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
        return true;
    }

    private static Point? CreatePoint(CoordinatesDto? coordinates)
    {
        if (coordinates is null)
        {
            return null;
        }

        return new Point(coordinates.Longitude, coordinates.Latitude) { SRID = 4326 };
    }
}