using AutoMapper;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.DTOs.WorkSchedules;
using CravePlan.Domain.Entities;
using NetTopologySuite.Geometries;

namespace CravePlan.Application.Mapping;

public sealed class RestaurantMappingProfile : Profile
{
    public RestaurantMappingProfile()
    {
        CreateMap<Address, AddressDto>();

        CreateMap<Restaurant, RestaurantSummaryDto>()
            .ForMember(destination => destination.City, options => options.MapFrom(source => source.Address.City));

        CreateMap<Restaurant, RestaurantDetailDto>()
            .ForMember(destination => destination.Coordinates, options => options.MapFrom(source => MapCoordinates(source.Coordinates)));

        CreateMap<WorkSchedule, WorkScheduleDto>();

        CreateMap<WorkScheduleEntry, WorkScheduleEntryDto>()
            .ForMember(destination => destination.DayOfWeek, options => options.MapFrom(source => (int)source.DayOfWeek))
            .ForMember(destination => destination.DayName, options => options.MapFrom(source => source.DayOfWeek.ToString()));
    }

    private static CoordinatesDto? MapCoordinates(Point? coordinates)
    {
        if (coordinates is null)
        {
            return null;
        }

        return new CoordinatesDto
        {
            Latitude = coordinates.Y,
            Longitude = coordinates.X,
        };
    }
}