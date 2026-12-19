namespace CeyizTakip.Core.Models;

/// <summary>
/// Ürün fotoğrafının Supabase Storage'daki yolu: "&lt;couple_id&gt;/&lt;item_id&gt;/&lt;rastgele&gt;.jpg".
/// İlk klasör çiftin id'sidir; sunucudaki erişim kuralları ve check kısıtı buna bakar
/// (supabase/migrations/20261219150000_item_photos.sql).
/// Fotoğraf her değiştiğinde yeni bir rastgele ad üretilir; böylece eşin telefonundaki önbellek
/// eski fotoğrafı göstermeye devam etmez.
/// </summary>
public static class ItemPhotoPath
{
    public const string Extension = ".jpg";

    public static string Create(Guid coupleId, Guid itemId, Guid fileId)
    {
        if (coupleId == Guid.Empty || itemId == Guid.Empty || fileId == Guid.Empty)
            throw new ArgumentException("Fotoğraf yolu için boş olmayan id'ler gerekir.");
        return $"{coupleId:D}/{itemId:D}/{fileId:N}{Extension}";
    }

    /// <summary>Yol bu çiftin klasöründe mi ve beklenen biçimde mi?</summary>
    public static bool IsValidFor(string? path, Guid coupleId)
    {
        if (string.IsNullOrEmpty(path))
            return false;

        var parts = path.Split('/');
        return parts.Length == 3
            && Guid.TryParse(parts[0], out var couple) && couple == coupleId
            && Guid.TryParse(parts[1], out _)
            && parts[2].EndsWith(Extension, StringComparison.Ordinal)
            && parts[2].Length > Extension.Length
            && !path.Contains("..", StringComparison.Ordinal);
    }
}
