using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Tests.Entities;

public sealed class DishImageTests
{
    [Fact]
    public void Constructor_SetsUploadedAtToUtcNow()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var dishImage = new DishImage("/images/dish-uploads/menu/photo.jpg", "photo.jpg");

        Assert.InRange(dishImage.UploadedAt, before, DateTime.UtcNow.AddSeconds(1));
    }

    [Fact]
    public void Constructor_WithBlankUrl_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new DishImage(" ", "photo.jpg"));
    }

    [Fact]
    public void Constructor_WithBlankFileName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new DishImage("/images/dish-uploads/menu/photo.jpg", " "));
    }
}