namespace CeyizTakip.Core.Models;

/// <summary>
/// Kategori adından tasarım fotoğrafını seçer (Resources/Images/photo_*.webp).
/// Ürünlere fotoğraf eklenemediği için (MVP dışı) ürün satırlarında da kategorinin fotoğrafı gösterilir.
/// Eşleşmeyen kategoriler için null döner; ekran o zaman sade bir renk kutusu ve kategori simgesi gösterir.
/// </summary>
public static class CategoryPhotos
{
    // Sıra önemli: ilk eşleşen kazanır ("Küçük Ev Aletleri" mutfaktan önce yakalanır).
    private static readonly (string Keyword, string File)[] Rules =
    [
        ("küçük ev alet", "photo_kettle.webp"),
        ("mutfak", "photo_kitchen.webp"),
        ("sofra", "photo_ceramics.webp"),
        ("servis", "photo_ceramics.webp"),
        ("yatak", "photo_bedroom.webp"),
        ("tekstil", "photo_linen.webp"),
        ("nevresim", "photo_linen.webp"),
        ("banyo", "photo_towels.webp"),
        ("havlu", "photo_towels.webp"),
        ("salon", "photo_dining.webp"),
        ("oturma", "photo_dining.webp"),
        ("yemek odası", "photo_dining.webp")
    ];

    /// <summary>Uygulamanın kendi fotoğrafları (kategoriden bağımsız sayfa görselleri için).</summary>
    public const string Hero = "photo_dining.webp";

    /// <summary>Kategori adına uyan fotoğraf dosyası ya da null.</summary>
    public static string? For(string? categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
            return null;

        var name = ToLowerTurkish(categoryName);
        foreach (var (keyword, file) in Rules)
            if (name.Contains(keyword, StringComparison.Ordinal))
                return file;
        return null;
    }

    private static string ToLowerTurkish(string text)
        => string.Create(text.Length, text, static (span, source) =>
        {
            for (int i = 0; i < source.Length; i++)
                span[i] = source[i] switch
                {
                    'İ' => 'i',
                    'I' => 'ı',
                    var c => char.ToLowerInvariant(c)
                };
        });
}
