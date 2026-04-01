namespace CravePlan.Application.DTOs.Tags;

public sealed class TagDto
{
    public Guid Id { get; init; }

    public Guid TagTypeId { get; init; }

    public string? TagTypeName { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Slug { get; init; } = string.Empty;

    public string? Icon { get; init; }

    public bool IsActive { get; init; }

    public DateTime CreatedAt { get; init; }
}
