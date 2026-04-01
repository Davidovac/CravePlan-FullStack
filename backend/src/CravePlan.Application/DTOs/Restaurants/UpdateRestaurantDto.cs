using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Restaurants;

public sealed class UpdateRestaurantDto
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string PhoneNumber { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    public string? Website { get; init; }

    public string? Email { get; init; }

    public IReadOnlyList<string> Images { get; init; } = [];

    public string? Thumbnail { get; init; }

    public bool ReservationEnabled { get; init; } = true;

    public IReadOnlyList<Guid> TagIds { get; init; } = [];

    public IReadOnlyList<UpdateCustomTagDto> CustomTags { get; init; } = [];

    [Required]
    public AddressDto Address { get; init; } = new();

    public CoordinatesDto? Coordinates { get; init; }
}