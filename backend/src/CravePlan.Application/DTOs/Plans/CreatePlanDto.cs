using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace CravePlan.Application.DTOs.Plans;

public sealed class CreatePlanDto
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MaxRestaurants { get; init; }

    [Range(1, int.MaxValue)]
    public int MaxMenusPerRestaurant { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; init; }

    public bool ReservationEnabled { get; init; } = true;

    [Range(0, int.MaxValue)]
    public int TrialDays { get; init; }

    public bool IsActive { get; init; } = true;

    public Dictionary<string, JsonElement> Features { get; init; } = [];
}