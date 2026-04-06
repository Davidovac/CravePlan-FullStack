using AutoMapper;
using CravePlan.Application.DTOs.Restaurants;
using CravePlan.Application.DTOs.Tables;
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
            .ForMember(destination => destination.Coordinates, options => options.MapFrom(source => MapCoordinates(source.Coordinates)))
            .ForMember(destination => destination.Tags, options => options.MapFrom(source => source.RestaurantTags));

        CreateMap<RestaurantTag, RestaurantTagDto>()
            .ForMember(destination => destination.TagId, options => options.MapFrom(source => source.TagId))
            .ForMember(destination => destination.TagName, options => options.MapFrom(source => source.Tag != null ? source.Tag.Name : null))
            .ForMember(destination => destination.TagTypeId, options => options.MapFrom(source => source.Tag != null ? source.Tag.TagTypeId : source.CustomTagTypeId!.Value))
            .ForMember(destination => destination.TagTypeName, options => options.MapFrom(source => source.Tag != null ? source.Tag.TagType.Name : source.CustomTagType!.Name))
            .ForMember(destination => destination.CustomValue, options => options.MapFrom(source => source.CustomValue));

        CreateMap<Table, TableDto>()
            .ForMember(destination => destination.PlacedAt, options => options.MapFrom(source => (int)source.PlacedAt))
            .ForMember(destination => destination.ReservableFrom, options => options.MapFrom(source => source.ReservableFrom.HasValue
                ? source.ReservableFrom.Value.ToString("HH:mm:ss")
                : null))
            .ForMember(destination => destination.ReservableTo, options => options.MapFrom(source => source.ReservableTo.HasValue
                ? source.ReservableTo.Value.ToString("HH:mm:ss")
                : null));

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