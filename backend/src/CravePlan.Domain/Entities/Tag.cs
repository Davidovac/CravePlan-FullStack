namespace CravePlan.Domain.Entities;

public sealed class Tag
{
    private Tag()
    {
    }

    public Tag(Guid tagTypeId, string name, string slug, string? icon, bool isActive = true)
    {
        if (tagTypeId == Guid.Empty)
        {
            throw new ArgumentException("TagTypeId is required.", nameof(tagTypeId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        Id = Guid.NewGuid();
        TagTypeId = tagTypeId;
        Name = name;
        Slug = slug;
        Icon = icon;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TagTypeId { get; private set; }

    public TagType TagType { get; private set; } = null!;

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Icon { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public void Update(Guid tagTypeId, string name, string slug, string? icon, bool isActive)
    {
        if (tagTypeId == Guid.Empty)
        {
            throw new ArgumentException("TagTypeId is required.", nameof(tagTypeId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        TagTypeId = tagTypeId;
        Name = name;
        Slug = slug;
        Icon = icon;
        IsActive = isActive;
    }
}