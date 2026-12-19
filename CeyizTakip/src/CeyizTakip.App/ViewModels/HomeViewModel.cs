using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Ana sayfa (tasarım: yolculuk_ana_ekran): düğüne kalan gün, yolculuk kartı (tamamlanma, alınan ürün,
/// kalan bütçe), öncelikli eksikler ve son eklenenler. Hiç ürün yoksa boş durum (benim_eyiz_yolculu_um_bo_durum).
/// Veri cihazdaki kopyadan okunur; ilk açılışta arka planda sunucuyla eşitlenir.
/// </summary>
public sealed partial class HomeViewModel(
    ICoupleService couples,
    IItemService items,
    IAuthService auth,
    INavigationService navigation) : BaseViewModel
{
    private const int FeaturedCount = 3;
    private Couple? _couple;
    private bool _initialSyncDone;

    [ObservableProperty]
    public partial string CoupleName { get; set; } = string.Empty;

    /// <summary>Başlık üstündeki etiket: "DÜĞÜNE 182 GÜN KALDI" (Türkçe büyük harf).</summary>
    [ObservableProperty]
    public partial string CountdownOverline { get; set; } = string.Empty;

    /// <summary>"Günaydın Ayşe, hazırlığın sakin bir ritimde ilerliyor."</summary>
    [ObservableProperty]
    public partial string Headline { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasItems))]
    public partial bool IsEmpty { get; set; }

    public bool HasItems => !IsEmpty;

    // ----- Yolculuk kartı -----

    [ObservableProperty]
    public partial string CompletionText { get; set; } = string.Format(Strings.JourneyCompleteFormat, 0);

    [ObservableProperty]
    public partial GridLength CompletionWidth { get; set; } = new(0, GridUnitType.Star);

    [ObservableProperty]
    public partial GridLength CompletionRestWidth { get; set; } = new(1, GridUnitType.Star);

    [ObservableProperty]
    public partial int BoughtCount { get; set; }

    [ObservableProperty]
    public partial string TotalCountText { get; set; } = string.Format(Strings.BoughtItemsTotalFormat, 0);

    [ObservableProperty]
    public partial string RemainingBudgetText { get; set; } = Money.FormatWhole(0);

    [ObservableProperty]
    public partial bool IsRemainingNegative { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMonthlyTarget))]
    public partial string? MonthlyTargetText { get; set; }

    public bool HasMonthlyTarget => MonthlyTargetText is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOverBudget))]
    public partial string? OverBudgetText { get; set; }

    public bool IsOverBudget => OverBudgetText is not null;

    // ----- Listeler -----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFeatured), nameof(IsFeaturedEmpty))]
    public partial IReadOnlyList<ItemRow> Featured { get; set; } = [];

    public bool HasFeatured => Featured.Count > 0;
    public bool IsFeaturedEmpty => !HasFeatured;

    [ObservableProperty]
    public partial IReadOnlyList<ItemRow> RecentlyAdded { get; set; } = [];

    // ----- Boş durum -----

    [ObservableProperty]
    public partial IReadOnlyList<Category> EmptyCategories { get; set; } = [];

    [ObservableProperty]
    public partial string CategoryCountText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    /// <summary>Sayfa görünürken çağrılır: yerel veriyi gösterir, ilk seferde arka planda eşitler.</summary>
    public async Task OnAppearingAsync()
    {
        items.Changed += OnItemsChanged;
        couples.Changed += OnCoupleChanged;
        // Düğün tarihi / bütçe sayfa kapalıyken değişmiş olabilir: her açılışta cihazdan yeniden oku.
        _couple = await couples.GetCachedCoupleAsync() ?? _couple;
        await LoadAsync();

        if (!_initialSyncDone)
        {
            _initialSyncDone = true;
            await SyncAsync(showError: false);
        }
    }

    public void OnDisappearing()
    {
        items.Changed -= OnItemsChanged;
        couples.Changed -= OnCoupleChanged;
    }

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
    private Task OpenItemAsync(ItemRow row) => navigation.GoToItemAsync(row.Id);

    [RelayCommand]
    private Task AddItemAsync() => navigation.GoToItemAsync(null);

    [RelayCommand]
    private Task OpenListsAsync() => navigation.GoToListsAsync();

    [RelayCommand]
    private Task OpenCategoryAsync(Category category) => navigation.GoToListsAsync(category.Id);

    [RelayCommand]
    private Task OpenBudgetAsync() => navigation.GoToBudgetAsync();

    [RelayCommand]
    private Task OpenJourneyAsync() => navigation.GoToJourneyAsync();

    [RelayCommand]
    private Task OpenCategoriesAsync() => navigation.GoToCategoriesAsync();

    /// <summary>Çeyiz bilgisini (tarih, bütçe) ve ürünleri sunucudan çeker.</summary>
    private async Task SyncAsync(bool showError)
    {
        try
        {
            ErrorMessage = null;
            _couple = await couples.GetMyCoupleAsync() ?? _couple;
            await items.SyncAsync();
            await LoadAsync();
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
            _couple ??= await couples.GetCachedCoupleAsync();
            var categories = await items.GetCategoriesAsync();
            var allItems = await items.GetItemsAsync();
            Rebuild(categories, allItems, DateTime.Now);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = ErrorMessages.From(ex);
        }
    }

    private void OnItemsChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () => await LoadAsync());

    /// <summary>Eş düğün tarihini ya da bütçeyi değiştirdi: yeni değerlerle yeniden çiz.</summary>
    private void OnCoupleChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            _couple = await couples.GetCachedCoupleAsync() ?? _couple;
            await LoadAsync();
        });

    private void Rebuild(IReadOnlyList<Category> categories, IReadOnlyList<Item> allItems, DateTime now)
    {
        var couple = _couple ?? new Couple();
        var today = DateOnly.FromDateTime(now);
        CoupleName = couple.Name;

        // Geri sayım ve selam
        var summary = BudgetCalculator.Summarize(couple, allItems, today);
        var countdown = summary.DaysUntilWedding switch
        {
            null => Strings.WeddingDateMissing,
            < 0 => Strings.WeddingPassed,
            0 => Strings.WeddingIsToday,
            int days => Strings.DaysLeftPrefix + string.Format(Strings.DaysLeftFormat, days) + Strings.DaysLeftSuffix
        };
        CountdownOverline = TurkishText.ToUpper(countdown);

        var greeting = now.Hour switch
        {
            < 12 => Strings.GreetingMorning,
            < 18 => Strings.GreetingDay,
            _ => Strings.GreetingEvening
        };
        var name = auth.CurrentDisplayName?.Trim();
        Headline = string.Format(Strings.HomeHeadlineFormat,
            string.IsNullOrEmpty(name) ? greeting : $"{greeting} {name}");

        IsEmpty = allItems.Count == 0;
        EmptyCategories = categories;
        CategoryCountText = string.Format(Strings.CategoryCountFormat, categories.Count);

        // Yolculuk kartı
        var completion = BudgetCalculator.CompletionOf(allItems);
        double ratio = completion.Total == 0 ? 0 : (double)completion.Bought / completion.Total;
        CompletionText = string.Format(Strings.JourneyCompleteFormat, completion.Percent);
        CompletionWidth = new GridLength(ratio, GridUnitType.Star);
        CompletionRestWidth = new GridLength(1 - ratio, GridUnitType.Star);
        BoughtCount = completion.Bought;
        TotalCountText = string.Format(Strings.BoughtItemsTotalFormat, completion.Total);

        RemainingBudgetText = Money.FormatWhole(summary.Remaining);
        IsRemainingNegative = summary.Remaining < 0;
        MonthlyTargetText = summary.MonthlyTarget > 0
            ? string.Format(Strings.MonthlyTargetFormat, Money.FormatWhole(summary.MonthlyTarget))
            : null;
        OverBudgetText = summary.TotalBudget > 0 && summary.IsOverBudget
            ? string.Format(Strings.OverBudgetFormat, Money.FormatWhole(summary.Planned - summary.Remaining))
            : null;

        // Öncelikli eksikler ve son eklenenler
        var categoryById = categories.ToDictionary(c => c.Id);
        Category? CategoryOf(Item i) => i.CategoryId is { } id ? categoryById.GetValueOrDefault(id) : null;

        Featured = BudgetCalculator.FeaturedToBuy(allItems, couple.WeddingDate, today, FeaturedCount)
            .Select(f => new ItemRow(f.Item, CategoryOf(f.Item), f.IsUrgent))
            .ToList();
        RecentlyAdded = Journey.RecentlyAdded(allItems)
            .Select(i => new ItemRow(i, CategoryOf(i)))
            .ToList();
    }
}
