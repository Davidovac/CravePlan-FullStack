namespace CravePlan.Domain.Entities;

public sealed class DishImage
{
    private readonly List<DishImageAssignment> _assignments = [];

    private DishImage()
    {
    }

    public DishImage(string url, string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        Id = Guid.NewGuid();
        Url = url;
        FileName = fileName;
        UploadedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public string Url { get; private set; } = string.Empty;

    public string FileName { get; private set; } = string.Empty;

    public DateTime UploadedAt { get; private set; }

    public IReadOnlyList<DishImageAssignment> Assignments => _assignments;
}