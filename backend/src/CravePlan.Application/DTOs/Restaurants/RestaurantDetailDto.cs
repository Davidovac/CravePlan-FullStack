using CravePlan.Application.DTOs.WorkSchedules;

namespace CravePlan.Application.DTOs.Restaurants;

public sealed class RestaurantDetailDto
{
    public Guid Id { get; init; }

    public Guid OwnerId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string? Website { get; init; }

    public string? Email { get; init; }

    public IReadOnlyList<string> Images { get; init; } = [];

    public string? Thumbnail { get; init; }

    public decimal AverageRating { get; init; }

    public int RatingCount { get; init; }

    public AddressDto Address { get; init; } = new();

    public CoordinatesDto? Coordinates { get; init; }

    public bool IsPublished { get; init; }

    public bool IsSuspended { get; init; }

    public bool ReservationEnabled { get; init; }

    public DateTime CreatedAt { get; init; }

    public IReadOnlyList<RestaurantTagDto> Tags { get; init; } = [];

    public WorkScheduleDto? WorkSchedule { get; init; }
}