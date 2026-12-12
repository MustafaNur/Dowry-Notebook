namespace CeyizTakip.Core.Models;

/// <summary>6 karakterlik davet kodu kuralları (sunucudaki '^[A-Z0-9]{6}$' kontrolüyle aynı).</summary>
public static class InviteCode
{
    public const int Length = 6;

    /// <summary>
    /// Kullanıcının yazdığı kodu düzenler: boşlukları atar, büyük harfe çevirir.
    /// Geçerli değilse null döner.
    /// </summary>
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var code = new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
        return code.Length == Length && code.All(char.IsAsciiLetterOrDigit) ? code : null;
    }

    /// <summary>
    /// Ekrandaki 6 kutucuk için yazılan kodun karakterleri: boşluklar atılır, büyük harfe çevrilir,
    /// eksik kutular boş metin olur, fazlası kesilir.
    /// </summary>
    public static IReadOnlyList<string> ToSlots(string? input)
    {
        var chars = (input ?? string.Empty)
            .Where(c => !char.IsWhiteSpace(c))
            .Select(c => char.ToUpperInvariant(c).ToString())
            .Take(Length)
            .ToList();

        while (chars.Count < Length)
            chars.Add(string.Empty);

        return chars;
    }
}
