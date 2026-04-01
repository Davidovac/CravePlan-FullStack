namespace CravePlan.Application.DTOs.Menus;

public sealed class DishImageDto
{
    public Guid Id { get; init; }

    public string Url { get; init; } = string.Empty;

    public string FileName { get; init; } = string.Empty;

    public DateTime UploadedAt { get; init; }
}