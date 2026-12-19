using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>Listenin üstündeki oda süzgeci çipi. Id boşsa "Tümü".</summary>
public sealed record FilterChip(Guid? Id, string Title, bool IsSelected)
{
    public bool IsNotSelected => !IsSelected;
}

/// <summary>
/// Çeyiz Listem (tasarım: Stitch "Alışveriş Listesi"): üstte oda çipleri, "Alınacak / Alındı" sekmeleri
/// ve fotoğraflı düz liste. Siparişteki ürünler "Alınacak" sekmesinde "Siparişte" yazısıyla durur.
/// Veri cihazdaki kopyadan okunur; aşağı çekince sunucuyla eşitlenir.
/// Kategoriler ekranından gelinirse liste o kategoriye süzülür (sorgu parametresi "category").
/// </summary>
public sealed partial class ListsViewModel(
    ICoupleService couples,
    IItemService items,
    INavigationService navigation) : BaseViewModel, IQueryAttributable
{
    private static readonly StringComparer TurkishComparer =
        StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), true);

    private IReadOnlyList<Item> _items = [];
    private IReadOnlyList<Category> _categories = [];
    private bool _initialSyncDone;

    [ObservableProperty]
    public partial string CoupleName { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowToBuy), nameof(EmptyText))]
    public partial bool ShowBought { get; set; }

    public bool ShowToBuy => !ShowBought;

    [ObservableProperty]
    public partial IReadOnlyList<ItemRow> Rows { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<FilterChip> Chips { get; set; } = [];

    [ObservableProperty]
    public partial string ToBuyTabText { get; set; } = string.Format(Strings.ToBuyTabFormat, 0);

    [ObservableProperty]
    public partial string BoughtTabText { get; set; } = string.Format(Strings.BoughtTabFormat, 0);

    /// <summary>Başlığın yanındaki özet: "24 alınacak • 28 alındı".</summary>
    [ObservableProperty]
    public partial string SummaryText { get; set; } = string.Format(Strings.ListsSummaryFormat, 0, 0);

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    public string EmptyText => ShowBought ? Strings.EmptyBought : Strings.EmptyToBuy;

    /// <summary>Süzülen kategori. <see cref="Guid.Empty"/> = kategorisiz ürünler; boşsa süzgeç yok.</summary>
    [ObservableProperty]
    public partial Guid? FilterCategoryId { get; set; }

    /// <summary>Shell, "//main/lists?category=..." ile gelindiğinde çağırır.</summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(Routes.CategoryParameter, out var value))
            FilterCategoryId = Guid.TryParse(value?.ToString(), out var id) ? id : null;
    }

    partial void OnFilterCategoryIdChanged(Guid? value) => Rebuild();

    partial void OnShowBoughtChanged(bool value) => Rebuild();

    /// <summary>Sayfa görünürken çağrılır: yerel veriyi gösterir, ilk seferde arka planda eşitler.</summary>
    public async Task OnAppearingAsync()
    {
        items.Changed += OnItemsChanged;
        CoupleName = (await couples.GetCachedCoupleAsync())?.Name ?? CoupleName;
        await LoadAsync();

        if (!_initialSyncDone)
        {
            _initialSyncDone = true;
            await SyncAsync(showError: false);
        }
    }

    public void OnDisappearing() => items.Changed -= OnItemsChanged;

    [RelayCommand]
    private void SelectToBuy() => ShowBought = false;

    [RelayCommand]
    private void SelectBought() => ShowBought = true;

    [RelayCommand]
    private void SelectChip(FilterChip chip) => FilterCategoryId = chip.Id;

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

    [RelayCommand]
    private Task OpenCategoriesAsync() => navigation.GoToCategoriesAsync();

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
        bool IsUncategorized(Item i) => i.CategoryId is not { } c || !categoryById.ContainsKey(c);

        // Çipler: Tümü + ürünü olan kategoriler (+ varsa Diğer)
        var used = _categories.Where(c => _items.Any(i => i.CategoryId == c.Id)).ToList();
        var chips = new List<FilterChip> { new(null, Strings.SeeAll, FilterCategoryId is null) };
        chips.AddRange(used.Select(c => new FilterChip(c.Id, c.Name, FilterCategoryId == c.Id)));
        if (_items.Any(IsUncategorized))
            chips.Add(new FilterChip(Guid.Empty, Strings.Uncategorized, FilterCategoryId == Guid.Empty));
        Chips = chips;

        // Süzgeç: sayılar ve liste yalnızca o kategoriden
        var filtered = FilterCategoryId switch
        {
            null => _items,
            { } id when id == Guid.Empty => _items.Where(IsUncategorized).ToList(),
            { } id => _items.Where(i => i.CategoryId == id).ToList()
        };

        int bought = filtered.Count(i => i.Status == ItemStatus.Bought);
        int toBuy = filtered.Count - bought;
        ToBuyTabText = string.Format(Strings.ToBuyTabFormat, toBuy);
        BoughtTabText = string.Format(Strings.BoughtTabFormat, bought);
        SummaryText = string.Format(Strings.ListsSummaryFormat, toBuy, bought);

        // Alınacaklarda: yaklaşan son tarih önce, sonra öncelik, sonra ad. Alınanlarda: en son alınan önce.
        var visible = filtered.Where(i => (i.Status == ItemStatus.Bought) == ShowBought);
        var ordered = ShowBought
            ? visible.OrderByDescending(i => i.BoughtAt ?? i.UpdatedAt).ThenBy(i => i.Name, TurkishComparer)
            : visible
                .OrderBy(i => i.NeededBy ?? DateOnly.MaxValue)
                .ThenBy(i => i.Priority)   // High, Normal, Low
                .ThenBy(i => i.Name, TurkishComparer);

        Rows = ordered
            .Select(i => new ItemRow(i, i.CategoryId is { } id ? categoryById.GetValueOrDefault(id) : null))
            .ToList();
    }
}
