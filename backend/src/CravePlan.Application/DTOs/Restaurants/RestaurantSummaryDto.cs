namespace CravePlan.Application.DTOs.Restaurants;

public sealed class RestaurantSummaryDto
{
    public Guid Id { get; init; }

    public Guid OwnerId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Thumbnail { get; init; }

    public decimal AverageRating { get; init; }

    public int RatingCount { get; init; }

    public string City { get; init; } = string.Empty;

    public bool IsPublished { get; init; }

    public bool IsSuspended { get; init; }

    public DateTime CreatedAt { get; init; }

    public bool ReservationEnabled { get; init; }
}