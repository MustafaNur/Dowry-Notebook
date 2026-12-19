using CeyizTakip.Core.Models;
using CeyizTakip.Core.Templates;

namespace CeyizTakip.Core.Tests;

public class CategoryPhotosTests
{
    [Theory]
    [InlineData("Mutfak Gereçleri", "photo_kitchen.webp")]
    [InlineData("Küçük Ev Aletleri", "photo_kettle.webp")]
    [InlineData("Sofra ve Servis", "photo_ceramics.webp")]
    [InlineData("Yatak Odası", "photo_bedroom.webp")]
    [InlineData("Ev Tekstili", "photo_linen.webp")]
    [InlineData("Banyo", "photo_towels.webp")]
    [InlineData("Salon / Oturma Odası", "photo_dining.webp")]
    [InlineData("YATAK ODASI", "photo_bedroom.webp")]   // büyük harf (I → ı)
    [InlineData("KÜÇÜK EV ALETLERİ", "photo_kettle.webp")]
    public void For_KnownCategories(string name, string expected)
        => Assert.Equal(expected, CategoryPhotos.For(name));

    [Theory]
    [InlineData("Beyaz Eşya")]
    [InlineData("Elektronik")]
    [InlineData("")]
    [InlineData(null)]
    public void For_Unknown_ReturnsNull(string? name)
        => Assert.Null(CategoryPhotos.For(name));

    [Fact]
    public void TemplateCategories_MostHavePhotos()
    {
        // Şablondaki 11 kategoriden 7'sinin fotoğrafı olmalı (şablon adı değişirse bu test uyarır).
        var names = TemplateCatalog.Default.Select(c => c.Name).ToList();
        Assert.Equal(7, names.Count(n => CategoryPhotos.For(n) is not null));
    }
}
