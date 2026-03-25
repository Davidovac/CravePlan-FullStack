using System.Text.Json;

namespace CravePlan.Domain.Entities;

public sealed class Plan
{
    private Plan()
    {
    }

    public Plan(
        string name,
        string description,
        int maxRestaurants,
        int maxMenusPerRestaurant,
        decimal price,
        bool reservationEnabled,
        int trialDays,
        bool isActive,
        Dictionary<string, JsonElement>? features = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxRestaurants);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxMenusPerRestaurant);
        ArgumentOutOfRangeException.ThrowIfNegative(trialDays);
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        MaxRestaurants = maxRestaurants;
        MaxMenusPerRestaurant = maxMenusPerRestaurant;
        Price = price;
        ReservationEnabled = reservationEnabled;
        TrialDays = trialDays;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
        Features = features is null ? [] : new Dictionary<string, JsonElement>(features);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int MaxRestaurants { get; private set; }

    public int MaxMenusPerRestaurant { get; private set; }

    public decimal Price { get; private set; }

    public bool ReservationEnabled { get; private set; } = true;

    public int TrialDays { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    public Dictionary<string, JsonElement> Features { get; private set; } = [];

    public void Update(
        string name,
        string description,
        int maxRestaurants,
        int maxMenusPerRestaurant,
        decimal price,
        bool reservationEnabled,
        int trialDays,
        bool isActive,
        Dictionary<string, JsonElement>? features)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxRestaurants);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxMenusPerRestaurant);
        ArgumentOutOfRangeException.ThrowIfNegative(trialDays);
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        Name = name;
        Description = description;
        MaxRestaurants = maxRestaurants;
        MaxMenusPerRestaurant = maxMenusPerRestaurant;
        Price = price;
        ReservationEnabled = reservationEnabled;
        TrialDays = trialDays;
        IsActive = isActive;
        Features = features is null ? [] : new Dictionary<string, JsonElement>(features);
    }
}