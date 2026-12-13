using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Kategoriler: her kategori için tutar ve alınan / toplam ürün; karta dokununca Liste o kategoriye süzülür.
/// Veri cihazdaki kopyadan okunur; aşağı çekince sunucuyla eşitlenir.
/// </summary>
public sealed partial class CategoriesViewModel(IItemService items, INavigationService navigation) : BaseViewModel
{
    private bool _initialSyncDone;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    public partial IReadOnlyList<CategoryCard> Categories { get; set; } = [];

    public bool IsEmpty => Categories.Count == 0;

    /// <summary>Başlığın altındaki özet: "8 kategori • 52 ürün".</summary>
    [ObservableProperty]
    public partial string SummaryText { get; set; } = string.Format(Strings.CategoriesSummaryFormat, 0, 0);

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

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

    [RelayCommand]
    private Task OpenCategoryAsync(CategoryCard card) =>
        navigation.GoToListsAsync(card.CategoryId ?? Guid.Empty);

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
            var categories = await items.GetCategoriesAsync();
            var allItems = await items.GetItemsAsync();
            Rebuild(categories, allItems);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = ErrorMessages.From(ex);
        }
    }

    private void OnItemsChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () => await LoadAsync());

    private void Rebuild(IReadOnlyList<Category> categories, IReadOnlyList<Item> allItems)
    {
        var nameById = categories.ToDictionary(c => c.Id, c => c.Name);
        Categories = BudgetCalculator.Overview(categories, allItems)
            .Select(o => new CategoryCard(
                o.CategoryId is { } id ? nameById[id] : Strings.Uncategorized, o))
            .ToList();

        int itemCount = allItems.Count(i => !i.IsDeleted);
        SummaryText = string.Format(Strings.CategoriesSummaryFormat, Categories.Count, itemCount);
    }
}
