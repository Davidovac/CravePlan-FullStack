namespace CravePlan.Application.DTOs.Restaurants;

public sealed class RestaurantTagDto
{
    public Guid? TagId { get; init; }

    public string? TagName { get; init; }

    public Guid TagTypeId { get; init; }

    public string TagTypeName { get; init; } = string.Empty;

    public string? CustomValue { get; init; }
}
