namespace CravePlan.Domain.Entities;

public sealed class RestaurantTag
{
    private RestaurantTag()
    {
    }

    public RestaurantTag(Guid restaurantId, Guid tagId)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("RestaurantId is required.", nameof(restaurantId));
        }

        if (tagId == Guid.Empty)
        {
            throw new ArgumentException("TagId is required.", nameof(tagId));
        }

        RestaurantId = restaurantId;
        TagId = tagId;
    }

    public Guid RestaurantId { get; private set; }

    public Restaurant Restaurant { get; private set; } = null!;

    public Guid TagId { get; private set; }

    public Tag Tag { get; private set; } = null!;
}