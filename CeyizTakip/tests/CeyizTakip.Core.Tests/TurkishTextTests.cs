using CeyizTakip.Core.Models;

namespace CeyizTakip.Core.Tests;

public class TurkishTextTests
{
    [Theory]
    [InlineData("Ev Tekstili", "EV TEKSTİLİ")]
    [InlineData("ılık iğne", "ILIK İĞNE")]
    [InlineData("Çeyiz & ev listesi", "ÇEYİZ & EV LİSTESİ")]
    [InlineData("Düğüne 182 gün kaldı", "DÜĞÜNE 182 GÜN KALDI")]
    [InlineData("Zaten BÜYÜK", "ZATEN BÜYÜK")]
    public void ToUpper_TurkceKuralaGoreBuyukHarfYapar(string input, string expected)
    {
        Assert.Equal(expected, TurkishText.ToUpper(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ToUpper_BosMetin_BosDoner(string? input)
    {
        Assert.Equal(string.Empty, TurkishText.ToUpper(input));
    }
}
