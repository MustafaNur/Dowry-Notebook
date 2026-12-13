using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Listeler: üstte "Alınacaklar / Alınanlar" sekmeleri, altta kategoriye göre gruplu ürünler.
/// Veri cihazdaki kopyadan okunur; aşağı çekince sunucuyla eşitlenir.
/// Kategoriler ekranından gelinirse liste o kategoriye süzülür (sorgu parametresi "category").
/// </summary>
public sealed partial class ListsViewModel(IItemService items, INavigationService navigation)
    : BaseViewModel, IQueryAttributable
{
    private IReadOnlyList<Item> _items = [];
    private IReadOnlyList<Category> _categories = [];
    private bool _initialSyncDone;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowToBuy), nameof(EmptyText))]
    public partial bool ShowBought { get; set; }

    public bool ShowToBuy => !ShowBought;

    [ObservableProperty]
    public partial IReadOnlyList<ItemGroup> Groups { get; set; } = [];

    [ObservableProperty]
    public partial string ToBuyTabText { get; set; } = string.Format(Strings.ToBuyTabFormat, 0);

    [ObservableProperty]
    public partial string BoughtTabText { get; set; } = string.Format(Strings.BoughtTabFormat, 0);

    /// <summary>Başlığın yanındaki özet: "18 eksik • 34 alındı".</summary>
    [ObservableProperty]
    public partial string SummaryText { get; set; } = string.Format(Strings.ListsSummaryFormat, 0, 0);

    [ObservableProperty]
    public partial bool IsEmpty { get; set; }

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    public string EmptyText => ShowBought ? Strings.EmptyBought : Strings.EmptyToBuy;

    /// <summary>Süzülen kategori. <see cref="Guid.Empty"/> = kategorisiz ürünler; boşsa süzgeç yok.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCategoryFilter))]
    public partial Guid? FilterCategoryId { get; set; }

    public bool HasCategoryFilter => FilterCategoryId is not null;

    [ObservableProperty]
    public partial string FilterCategoryName { get; set; } = string.Empty;

    /// <summary>Shell, "//main/lists?category=..." ile gelindiğinde çağırır.</summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(Routes.CategoryParameter, out var value))
            FilterCategoryId = Guid.TryParse(value?.ToString(), out var id) ? id : null;
    }

    partial void OnFilterCategoryIdChanged(Guid? value) => Rebuild();

    [RelayCommand]
    private void ClearCategoryFilter() => FilterCategoryId = null;

    /// <summary>Sayfa görünürken çağrılır: yerel veriyi gösterir, ilk seferde arka planda eşitler.</summary>
    public async Task OnAppearingAsync()
    {
        items.Changed += OnItemsChanged;
        await LoadAsync();

        if (!_initialSyncDone)
        {
            _initialSyncDone = true;
            await SyncAsync(showError: false);
        }
    }

    public void OnDisappearing() => items.Changed -= OnItemsChanged;

    partial void OnShowBoughtChanged(bool value) => Rebuild();

    [RelayCommand]
    private void SelectToBuy() => ShowBought = false;

    [RelayCommand]
    private void SelectBought() => ShowBought = true;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            await SyncAsync(showError: true);
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    // RunAsync kullanılmaz: o, iş sürerken gelen çağrıları atlar; burada her dokunuş işlenmeli.
    [RelayCommand]
    private async Task ToggleStatusAsync(ItemRow row)
    {
        try
        {
            await items.ToggleStatusAsync(row.Id);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = ErrorMessages.From(ex);
        }
    }

    [RelayCommand]
    private Task OpenItemAsync(ItemRow row) => navigation.GoToItemAsync(row.Id);

    [RelayCommand]
    private Task AddItemAsync() => navigation.GoToItemAsync(null);

    private async Task SyncAsync(bool showError)
    {
        try
        {
            ErrorMessage = null;
            await items.SyncAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (showError)
                ErrorMessage = Strings.SyncFailed;
        }
    }

    private async Task LoadAsync()
    {
        try
        {
            _categories = await items.GetCategoriesAsync();
            _items = await items.GetItemsAsync();
            Rebuild();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = ErrorMessages.From(ex);
        }
    }

    private void OnItemsChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () => await LoadAsync());

    private void Rebuild()
    {
        var categoryById = _categories.ToDictionary(c => c.Id);

        // Kategori süzgeci: sayılar ve liste yalnızca o kategoriden
        var filtered = FilterCategoryId switch
        {
            null => _items,
            { } id when id == Guid.Empty =>
                _items.Where(i => i.CategoryId is not { } c || !categoryById.ContainsKey(c)).ToList(),
            { } id => _items.Where(i => i.CategoryId == id).ToList()
        };
        FilterCategoryName = FilterCategoryId is { } fid && categoryById.TryGetValue(fid, out var fc)
            ? fc.Name
            : Strings.Uncategorized;

        var toBuy = filtered.Count(i => i.Status == ItemStatus.ToBuy);
        ToBuyTabText = string.Format(Strings.ToBuyTabFormat, toBuy);
        BoughtTabText = string.Format(Strings.BoughtTabFormat, filtered.Count - toBuy);
        SummaryText = string.Format(Strings.ListsSummaryFormat, toBuy, filtered.Count - toBuy);

        var status = ShowBought ? ItemStatus.Bought : ItemStatus.ToBuy;
        var visible = filtered.Where(i => i.Status == status);

        // Alınacaklarda: yaklaşan son tarih önce, sonra öncelik, sonra ad.
        var ordered = ShowBought
            ? visible.OrderBy(i => i.Name, StringComparer.Create(TurkishCulture, true))
            : visible
                .OrderBy(i => i.NeededBy ?? DateOnly.MaxValue)
                .ThenBy(i => i.Priority)   // High, Normal, Low
                .ThenBy(i => i.Name, StringComparer.Create(TurkishCulture, true));

        Groups = ordered
            .GroupBy(i => i.CategoryId is { } id && categoryById.ContainsKey(id) ? id : (Guid?)null)
            .OrderBy(g => g.Key is { } id ? categoryById[id].SortOrder : int.MaxValue)
            .Select(g => new ItemGroup(
                g.Key is { } id ? categoryById[id].Name : Strings.Uncategorized,
                g.Select(i => new ItemRow(i))))
            .ToList();

        IsEmpty = Groups.Count == 0;
    }

    private static readonly System.Globalization.CultureInfo TurkishCulture =
        System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
}
