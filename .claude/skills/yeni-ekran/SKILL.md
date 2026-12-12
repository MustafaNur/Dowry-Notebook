---
name: yeni-ekran
description: >-
  Çeyiz Takip'e yeni bir sayfa (ekran) ekleme veya var olan bir ekranı yeniden
  tasarlama kalıbı: XAML View + ViewModel + DI kaydı + Shell rotası + INavigationService
  + Strings.cs'te Türkçe metinler + tasarım çizimine uyum. Use when: "yeni ekran",
  "yeni sayfa", "sayfa ekle", "ekranı yeniden tasarla", "tasarıma uydur", "ViewModel ekle",
  "route ekle", "Giriş/Eşleşme/Kurulum tasarımı", "Ekle düğmesi". Do not use for:
  yalnızca iş mantığı (Core'a yaz, test et), yalnızca SQL değişikliği (yeni-migration).
---

# Yeni ekran (Çeyiz Takip)

Ayrıntılı MAUI bilgisi için gerektiğinde şu skill'leri de yükle: `maui-shell-navigation`,
`maui-data-binding`, `maui-collectionview`, `maui-dependency-injection`, `maui-theming`,
`maui-safe-area`. Bu skill yalnızca bu projenin kalıbını anlatır. Örnek olarak
`SettingsPage` + `SettingsViewModel` en güncel ve en temiz örnektir; yeni kod ona benzemeli.

App klasörü: `CeyizTakip/src/CeyizTakip.App/` (aşağıdaki yollar buna göre).

## 0. Tasarımı bul

- Çizimler: `docs/tasarim/ekranlar.html` (tüm ekranlar) ve `docs/tasarim/ekran/<ekran>.png`.
  Önce PNG'yi Read ile aç, renk/boşluk ayrıntısı için HTML'deki ilgili bölümü oku.
- Renk ve stiller **yalnızca** `Resources/Styles/Colors.xaml` ve `Styles.xaml`'den gelir.
  Sabit renk (`#...`) yazma; yeni renk gerekiyorsa önce Colors.xaml'e açık/koyu çiftiyle ekle.
- Kullanılabilir stiller: `DisplayTitle`, `Title`, `Header`, `SectionHeader`, `Muted`,
  `FieldLabel`, `Caption`, `Money`, `BigNumber`, `ErrorText`, `FieldBorder`, `Card`, `HeroCard`,
  `ListRow`, `IconTile`, `Chip`/`ChipSelected`, `Badge*`, `SegmentButton*`, `SecondaryButton`,
  `DangerButton`, `LinkButton`, `FabButton`, `CheckButton`, `SuccessNote`, `DangerNote`, `Divider`.
  Yeni stil eklemeden önce bunlardan birinin işe yarayıp yaramadığına bak.
- Yazı tipleri adla: başlıklar `SerifMedium`/`SerifSemiBold`/`SerifBold`, gövde
  `Sans`/`SansMedium`/`SansSemiBold`/`SansBold`. `FontAttributes="Bold"` kullanma.
- Tema rengi: `{toolkit:AppThemeResource Ad}` (açık/koyu otomatik).

## 1. Metinler → `Resources/Strings/Strings.cs`

- Ekrandaki her Türkçe metin buraya `public const string` olarak, ekranın adını taşıyan
  bir `// Bölüm` yorumu altında eklenir. Ad İngilizce, değer Türkçe.
- XAML'de `{x:Static s:Strings.Ad}`, C#'ta `Strings.Ad`. XAML veya ViewModel'e doğrudan
  Türkçe metin yazma.
- Hata/uyarı metinleri kısa, kullanıcıyı suçlamayan ve ne yapacağını söyleyen cümleler olsun
  (gerekirse `ux-copy` skill'i).

## 2. ViewModel → `ViewModels/<Ad>ViewModel.cs`

```csharp
namespace CeyizTakip.App.ViewModels;

/// <summary>Türkçe: ekran ne yapar.</summary>
public sealed partial class FooViewModel(
    ICoupleService couples,
    INavigationService navigation) : BaseViewModel
{
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    public async Task OnAppearingAsync() =>
        await RunAsync(async () => { /* yerel depodan oku */ });

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () => { /* ... */ });
}
```

Kurallar:
- `BaseViewModel`'den türet; servis çağrılarını `RunAsync` içinde yap (meşgul durumu ve Türkçe
  hata mesajı `IsBusy` / `ErrorMessage` ile otomatik gelir).
- `[ObservableProperty]` **partial property** biçiminde (yukarıdaki gibi), alan (field) değil.
- Servisler arayüzle ve primary constructor ile gelir; `Shell.Current`'a ViewModel'den
  dokunma, `INavigationService` kullan.
- Veri her zaman yerel depodan okunur (servisin `GetCached...` yöntemleri); eş değişiklikleri
  için servisin `Changed` olayına `OnAppearing`'de abone ol, `OnDisappearing`'de çık.
  Olay içinde UI güncellemesi `MainThread.BeginInvokeOnMainThread` ile.
- Para `decimal`, metin girişi `MoneyParser` ile çözülür, gösterim `Money` / `tr-TR`.
- `.Result` / `.Wait()` yok.
- Hesap/doğrulama mantığı (tarih, bütçe, kurallar) ViewModel'e değil
  `CeyizTakip.Core`'a yazılır ve `tests/CeyizTakip.Core.Tests`'te testi eklenir.
- Sorgu parametresi alan sayfalarda `IQueryAttributable` (bkz. `ItemDetailViewModel`).

## 3. View → `Views/<Ad>Page.xaml` + `.xaml.cs`

XAML başı:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<!-- <Ekran adı> (tasarım: docs/tasarim/ekranlar.html, "<Bölüm>") -->
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:toolkit="http://schemas.microsoft.com/dotnet/2022/maui/toolkit"
             xmlns:vm="clr-namespace:CeyizTakip.App.ViewModels"
             xmlns:s="clr-namespace:CeyizTakip.App.Resources.Strings"
             x:Class="CeyizTakip.App.Views.FooPage"
             x:DataType="vm:FooViewModel"
             Shell.NavBarIsVisible="False"
             Title="{x:Static s:Strings.FooTitle}">
```

- `x:DataType` zorunlu (derlenmiş binding); `DataTemplate`'lerde de satır tipinin `x:DataType`'ı.
- Code-behind yalnızca ViewModel'i alır, `BindingContext`'e atar ve yaşam döngüsünü iletir
  (bkz. `SettingsPage.xaml.cs`). İş mantığı code-behind'a yazılmaz.
- Listeler `CollectionView` ile (`ListView` değil).

## 4. Kayıt ve yönlendirme

1. `MauiProgram.cs` → `RegisterPages`: `services.AddTransient<FooPage>();` ve
   `services.AddTransient<FooViewModel>();` (sayfalar ve ViewModel'ler Transient).
2. `Services/NavigationService.cs` → `Routes` sınıfına `public const string Foo = "foo";`
3. Sayfanın türüne göre:
   - **Ana akış ekranı** (giriş, eşleşme gibi tek başına): `AppShell.xaml`'e
     `<ShellContent Route="foo" Shell.NavBarIsVisible="False" ContentTemplate="{DataTemplate views:FooPage}" />`;
     gidiş `//foo`.
   - **Alt menü sekmesi**: `AppShell.xaml` içindeki `<TabBar Route="main">`'e `ShellContent`
     (sekme adı Strings'te `Tab...`). Alt menü CLAUDE.md §9'da sabit: yeni sekme eklemeden önce kullanıcıya sor.
   - **Üstüne açılan sayfa** (detay gibi): `AppShell.xaml.cs` içinde
     `Routing.RegisterRoute(Routes.Foo, typeof(FooPage));`; gidiş göreli (`foo?id=...`).
4. `INavigationService` + `NavigationService`'e `GoToFooAsync(...)` ekle.
   Giriş → eşleşme → kurulum → ana sayfa sırası değişiyorsa `GoToStartAsync`'i de güncelle.

## 5. Bitir

- `dotnet build CeyizTakip/src/CeyizTakip.App/CeyizTakip.App.csproj -f net10.0-android`
- Core'a dokunulduysa `dotnet test CeyizTakip/tests/CeyizTakip.Core.Tests`
- Görsel kontrol için `android-calistir` skill'iyle emülatörde açıp ekran görüntüsünü
  tasarım PNG'siyle karşılaştır; hem açık hem koyu temada bak.
- MVP kapsamı dışında bir öğe (fotoğraf, bildirim, paylaşım …) tasarımda olsa bile kullanıcı
  istemeden ekleme.
