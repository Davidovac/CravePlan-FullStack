namespace CravePlan.Domain.Entities;

public sealed class RestaurantTag
{
    private RestaurantTag()
    {
    }

    public static RestaurantTag Standard(Guid restaurantId, Guid tagId)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("RestaurantId is required.", nameof(restaurantId));
        }

        if (tagId == Guid.Empty)
        {
            throw new ArgumentException("TagId is required.", nameof(tagId));
        }

        return new RestaurantTag
        {
            RestaurantId = restaurantId,
            TagId = tagId
        };
    }

    public static RestaurantTag Custom(Guid restaurantId, Guid customTagTypeId, string customValue)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("RestaurantId is required.", nameof(restaurantId));
        }

        if (customTagTypeId == Guid.Empty)
        {
            throw new ArgumentException("CustomTagTypeId is required.", nameof(customTagTypeId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(customValue);

        return new RestaurantTag
        {
            RestaurantId = restaurantId,
            CustomTagTypeId = customTagTypeId,
            CustomValue = customValue.Trim()
        };
    }

    public Guid Id { get; private set; }

    public Guid RestaurantId { get; private set; }

    public Restaurant Restaurant { get; private set; } = null!;

    public Guid? TagId { get; private set; }

    public Tag? Tag { get; private set; }

    public Guid? CustomTagTypeId { get; private set; }

    public TagType? CustomTagType { get; private set; }

    public string? CustomValue { get; private set; }
}