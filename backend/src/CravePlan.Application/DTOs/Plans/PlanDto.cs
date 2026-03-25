using System.Text.Json;

namespace CravePlan.Application.DTOs.Plans;

public sealed class PlanDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public int MaxRestaurants { get; init; }

    public int MaxMenusPerRestaurant { get; init; }

    public decimal Price { get; init; }

    public bool ReservationEnabled { get; init; }

    public int TrialDays { get; init; }

    public bool IsActive { get; init; }

    public DateTime CreatedAt { get; init; }

    public Dictionary<string, JsonElement> Features { get; init; } = [];
}