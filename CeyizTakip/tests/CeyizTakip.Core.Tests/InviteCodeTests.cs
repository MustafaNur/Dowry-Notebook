using CeyizTakip.Core.Models;

namespace CeyizTakip.Core.Tests;

public class InviteCodeTests
{
    [Theory]
    [InlineData("ABC123", "ABC123")]
    [InlineData("abc123", "ABC123")]
    [InlineData(" ab c1 23 ", "ABC123")]
    public void Normalize_GecerliKod_BuyukHarfVeBosluksuzDoner(string input, string expected)
    {
        Assert.Equal(expected, InviteCode.Normalize(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ABC12")]
    [InlineData("ABC1234")]
    [InlineData("ABC-12")]
    [InlineData("ÇAĞ123")]
    public void Normalize_GecersizKod_NullDoner(string? input)
    {
        Assert.Null(InviteCode.Normalize(input));
    }

    [Fact]
    public void ToSlots_KisaKod_BuyukHarfVeBosKutular()
    {
        Assert.Equal(["4", "R", "N", "B", "", ""], InviteCode.ToSlots(" 4r nb"));
    }

    [Fact]
    public void ToSlots_Bos_AltiBosKutu()
    {
        Assert.Equal(["", "", "", "", "", ""], InviteCode.ToSlots(null));
    }

    [Fact]
    public void ToSlots_UzunKod_AltiyaKesilir()
    {
        Assert.Equal(["A", "B", "C", "1", "2", "3"], InviteCode.ToSlots("abc1234"));
    }
}
