using NetTopologySuite.Geometries;

namespace CravePlan.Domain.Entities;

public sealed class Restaurant
{
    private readonly List<Menu> _menus = [];
    private readonly List<RestaurantTag> _restaurantTags = [];
    private readonly List<Table> _tables = [];

    private Restaurant()
    {
    }

    public Restaurant(
        Guid ownerId,
        string name,
        string phoneNumber,
        string description,
        Address address,
        Point? coordinates,
        string? website = null,
        string? email = null,
        IEnumerable<string>? images = null,
        string? thumbnail = null,
        bool reservationEnabled = true)
    {
        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException("OwnerId is required.", nameof(ownerId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(address);

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Name = name;
        PhoneNumber = phoneNumber;
        Description = description;
        Address = address;
        Coordinates = coordinates;
        Website = website;
        Email = email;
        Images = images?.ToList() ?? [];
        Thumbnail = thumbnail;
        AverageRating = 0;
        RatingCount = 0;
        IsPublished = false;
        IsSuspended = false;
        ReservationEnabled = reservationEnabled;
        CreatedAt = DateTime.UtcNow;
        WorkSchedule = new WorkSchedule(Id);
    }

    public Guid Id { get; private set; }

    public Guid OwnerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string? Website { get; private set; }

    public string? Email { get; private set; }

    public List<string> Images { get; private set; } = [];

    public string? Thumbnail { get; private set; }

    public decimal AverageRating { get; private set; }

    public int RatingCount { get; private set; }

    public Point? Coordinates { get; private set; }

    public Address Address { get; private set; } = null!;

    public bool IsPublished { get; private set; }

    public bool IsSuspended { get; private set; }

    public bool ReservationEnabled { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public WorkSchedule WorkSchedule { get; private set; } = null!;

    public IReadOnlyList<Table> Tables => _tables;

    public IReadOnlyList<Menu> Menus => _menus;

    public IReadOnlyList<RestaurantTag> RestaurantTags => _restaurantTags;

    public void Update(
        string name,
        string phoneNumber,
        string description,
        Address address,
        Point? coordinates,
        string? website,
        string? email,
        IEnumerable<string>? images,
        string? thumbnail,
        bool reservationEnabled)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(address);

        Name = name;
        PhoneNumber = phoneNumber;
        Description = description;
        Address = address;
        Coordinates = coordinates;
        Website = website;
        Email = email;
        Images = images?.ToList() ?? [];
        Thumbnail = thumbnail;
        ReservationEnabled = reservationEnabled;
    }

    public void Publish()
    {
        IsPublished = true;
    }

    public void Unpublish()
    {
        IsPublished = false;
    }

    public void Suspend()
    {
        IsSuspended = true;
    }

    public void Unsuspend()
    {
        IsSuspended = false;
    }
}