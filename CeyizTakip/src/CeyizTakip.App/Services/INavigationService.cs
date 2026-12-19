namespace CeyizTakip.App.Services;

/// <summary>Sayfalar arası geçiş. ViewModel'ler Shell'e doğrudan bağlı kalmasın diye.</summary>
public interface INavigationService
{
    Task GoToLoginAsync();
    Task GoToPairingAsync();
    Task GoToSetupAsync();
    Task GoToMainAsync();

    /// <summary>
    /// Alt menüde "Çeyiz Listem" sekmesine geçer. categoryId verilirse liste o kategoriye süzülür
    /// (<see cref="Guid.Empty"/> = kategorisiz ürünler); verilmezse süzgeç kalkar.
    /// </summary>
    Task GoToListsAsync(Guid? categoryId = null);

    /// <summary>Alt menüde "Bütçe" sekmesine geçer.</summary>
    Task GoToBudgetAsync();

    /// <summary>Alt menüde "Profil" (ayarlar) sekmesine geçer.</summary>
    Task GoToSettingsAsync();

    /// <summary>Kategoriler sayfasını sekmelerin üstüne açar.</summary>
    Task GoToCategoriesAsync();

    /// <summary>"Benim Çeyiz Yolculuğum" sayfasını sekmelerin üstüne açar.</summary>
    Task GoToJourneyAsync();

    /// <summary>Ürün detayını açar. id boşsa yeni ürün.</summary>
    Task GoToItemAsync(Guid? id);

    /// <summary>Bir önceki sayfaya döner.</summary>
    Task GoBackAsync();

    /// <summary>Oturum ve çeyiz durumuna göre doğru ekrana gider (giriş → eşleşme → kurulum → ana sayfa).</summary>
    Task GoToStartAsync();
}
