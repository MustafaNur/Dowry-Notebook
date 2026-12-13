namespace CeyizTakip.Core.Models;

/// <summary>
/// Türkçe metin yardımcıları. Android'de culture'a bağlı ToUpper("tr-TR") her zaman
/// Türkçe kuralı uygulamıyor ("Ev tekstili" → "EV TEKSTILI"); bu yüzden i/ı elle çevrilir.
/// </summary>
public static class TurkishText
{
    /// <summary>Türkçe büyük harf: i → İ, ı → I, diğer harfler olağan büyük hâline.</summary>
    public static string ToUpper(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return string.Create(text.Length, text, static (span, source) =>
        {
            for (int i = 0; i < source.Length; i++)
            {
                span[i] = source[i] switch
                {
                    'i' => 'İ',
                    'ı' => 'I',
                    var c => char.ToUpperInvariant(c)
                };
            }
        });
    }
}
