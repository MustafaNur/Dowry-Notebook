using CommunityToolkit.Maui;

namespace CeyizTakip.App.Resources.Styles;

/// <summary>
/// Colors.xaml'daki her AppThemeColor için o anki temanın rengini "Theme" + anahtar adıyla
/// (ör. ThemePrimary) düz renk kaynağı olarak tutar ve tema değişince yeniler.
/// </summary>
/// <remarks>
/// {toolkit:AppThemeResource} DataTrigger / VisualState içindeki Setter'larda tetikleyici
/// çalıştığı andaki renkte kalır, tema değişince güncellenmez. Bu yüzden tetikleyicilerde
/// {DynamicResource ThemeAnahtar} kullanılır; normal özelliklerde ve stillerde
/// AppThemeResource kullanılmaya devam eder.
/// </remarks>
public static class ThemeColors
{
    public const string Prefix = "Theme";

    /// <summary>Kaynakları şimdiki temaya göre yazar ve tema değişikliklerini dinlemeye başlar.</summary>
    // RequestedThemeChanged işleyicileri zayıf referansla tutar (WeakEventManager); lambda başka
    // yerde tutulmazsa çöp toplayıcı onu siler ve olay bir daha gelmez. Bu alan onu canlı tutar.
    private static EventHandler<AppThemeChangedEventArgs>? _onThemeChanged;

    public static void Register(Application app)
    {
        Apply(app);
        _onThemeChanged = (_, _) => Apply(app);
        app.RequestedThemeChanged += _onThemeChanged;
    }

    private static void Apply(Application app)
    {
        var dark = app.RequestedTheme == AppTheme.Dark;

        // Önce topla, sonra yaz: sözlük dolaşılırken değiştirilmesin.
        // Değerler anahtar üzerinden okunur: XAML kaynakları ilk istendiklerinde oluşturulur.
        var colors = new List<(string Key, AppThemeColor Color)>();
        foreach (var dictionary in Enumerate(app.Resources))
        {
            foreach (var key in dictionary.Keys.ToList())
            {
                if (dictionary.TryGetValue(key, out var value) && value is AppThemeColor color)
                    colors.Add((key, color));
            }
        }

        foreach (var (key, color) in colors)
        {
            var value = (dark ? color.Dark : color.Light) ?? color.Default;
            if (value is not null)
                app.Resources[Prefix + key] = value;
        }
    }

    private static IEnumerable<ResourceDictionary> Enumerate(ResourceDictionary dictionary)
    {
        yield return dictionary;
        foreach (var merged in dictionary.MergedDictionaries)
            foreach (var inner in Enumerate(merged))
                yield return inner;
    }
}
