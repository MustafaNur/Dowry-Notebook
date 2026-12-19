using CeyizTakip.Core.Models;

namespace CeyizTakip.Core.Tests;

public class ItemPhotoPathTests
{
    private static readonly Guid Couple = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid ItemId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid File = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public void Create_StartsWithCoupleFolder()
    {
        var path = ItemPhotoPath.Create(Couple, ItemId, File);

        Assert.Equal(
            "11111111-1111-1111-1111-111111111111/22222222-2222-2222-2222-222222222222/33333333333333333333333333333333.jpg",
            path);
    }

    [Fact]
    public void Create_EmptyId_Throws()
    {
        Assert.Throws<ArgumentException>(() => ItemPhotoPath.Create(Guid.Empty, ItemId, File));
        Assert.Throws<ArgumentException>(() => ItemPhotoPath.Create(Couple, Guid.Empty, File));
        Assert.Throws<ArgumentException>(() => ItemPhotoPath.Create(Couple, ItemId, Guid.Empty));
    }

    [Fact]
    public void IsValidFor_OwnPath_True()
    {
        Assert.True(ItemPhotoPath.IsValidFor(ItemPhotoPath.Create(Couple, ItemId, File), Couple));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("foto.jpg")]
    [InlineData("11111111-1111-1111-1111-111111111111/foto.jpg")]
    [InlineData("11111111-1111-1111-1111-111111111111/22222222-2222-2222-2222-222222222222/foto.png")]
    [InlineData("11111111-1111-1111-1111-111111111111/22222222-2222-2222-2222-222222222222/.jpg")]
    [InlineData("99999999-9999-9999-9999-999999999999/22222222-2222-2222-2222-222222222222/a.jpg")]
    [InlineData("11111111-1111-1111-1111-111111111111/../a.jpg")]
    public void IsValidFor_BadOrForeignPath_False(string? path)
    {
        Assert.False(ItemPhotoPath.IsValidFor(path, Couple));
    }

    [Fact]
    public void NewFileId_GivesNewPath()
    {
        Assert.NotEqual(
            ItemPhotoPath.Create(Couple, ItemId, Guid.NewGuid()),
            ItemPhotoPath.Create(Couple, ItemId, Guid.NewGuid()));
    }
}
