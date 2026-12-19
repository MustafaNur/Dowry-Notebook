using System.Globalization;
using CeyizTakip.App.Controls;
using CeyizTakip.App.Data.Local;
using CeyizTakip.App.Services;
using CeyizTakip.App.ViewModels;
using CeyizTakip.App.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace CeyizTakip.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Uygulama telefonun dilinden bağımsız olarak Türkçe biçim kullanır
        // (ay adları, ₺1.250,00 gibi para ve tarih gösterimi).
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkish;
        CultureInfo.DefaultThreadCurrentUICulture = turkish;
        CultureInfo.CurrentCulture = turkish;
        CultureInfo.CurrentUICulture = turkish;

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureMauiHandlers(handlers =>
            {
#if ANDROID
                // Alt menü yazıları Lato olsun (bkz. Platforms/Android/TabBarFontShellRenderer.cs)
                handlers.AddHandler<Shell, TabBarFontShellRenderer>();
#endif
            })
            .ConfigureFonts(fonts =>
            {
                // "Contemporary Heirloom" tasarım dili.
                // Başlıklar: Crimson Pro (serif). Gövde: Lato. Tutarlar ve sayılar: Spline Sans Mono.
                // Her kalınlık ayrı adla kayıtlı; stillerde FontAttributes="Bold" yerine bu adlar kullanılır.
                // Lato'nun orta / yarı kalın kesimi yok: SansMedium normal, SansSemiBold kalın kesime gider.
                fonts.AddFont("CrimsonPro-Medium.ttf", "SerifMedium");
                fonts.AddFont("CrimsonPro-SemiBold.ttf", "SerifSemiBold");
                fonts.AddFont("CrimsonPro-Bold.ttf", "SerifBold");
                fonts.AddFont("Lato-Regular.ttf", "Sans");
                fonts.AddFont("Lato-Regular.ttf", "SansMedium");
                fonts.AddFont("Lato-Bold.ttf", "SansSemiBold");
                fonts.AddFont("Lato-Bold.ttf", "SansBold");
                fonts.AddFont("SplineSansMono-Medium.ttf", "Mono");
            });

        PlainFields.Configure();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        RegisterServices(builder.Services);
        RegisterPages(builder.Services);

        return builder.Build();
    }

    private static void RegisterServices(IServiceCollection services)
    {
        var settings = SupabaseSettings.Load();
        services.AddSingleton(settings);

        services.AddSingleton<SecureStorageSessionHandler>();
        services.AddSingleton(sp => new Supabase.Client(
            // Ayar yoksa geçersiz ama zararsız bir adres verilir; açılış ekranı uyarı gösterir.
            settings.IsValid ? settings.Url : "https://ayar-eksik.invalid",
            settings.IsValid ? settings.PublishableKey : "ayar-eksik",
            new Supabase.SupabaseOptions
            {
                AutoRefreshToken = true,
                // Realtime'a giriş yapılıp çeyiz bilinince RealtimeService bağlanır (açılışta değil).
                AutoConnectRealtime = false,
                SessionHandler = sp.GetRequiredService<SecureStorageSessionHandler>()
            }));

        services.AddSingleton<LocalDatabase>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<ICoupleService, CoupleService>();
        services.AddSingleton<IItemService, ItemService>();
        services.AddSingleton<IPhotoService, PhotoService>();
        services.AddSingleton<IRealtimeService, RealtimeService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<INavigationService, NavigationService>();
    }

    private static void RegisterPages(IServiceCollection services)
    {
        services.AddSingleton<AppShell>();

        services.AddTransient<StartupPage>();
        services.AddTransient<StartupViewModel>();
        services.AddTransient<LoginPage>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<PairingPage>();
        services.AddTransient<PairingViewModel>();
        services.AddTransient<SetupPage>();
        services.AddTransient<SetupViewModel>();

        services.AddTransient<HomePage>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<ListsPage>();
        services.AddTransient<ListsViewModel>();
        services.AddTransient<ItemDetailPage>();
        services.AddTransient<ItemDetailViewModel>();
        services.AddTransient<BudgetPage>();
        services.AddTransient<BudgetViewModel>();
        services.AddTransient<CategoriesPage>();
        services.AddTransient<CategoriesViewModel>();
        services.AddTransient<JourneyPage>();
        services.AddTransient<JourneyViewModel>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<SettingsViewModel>();
    }
}
