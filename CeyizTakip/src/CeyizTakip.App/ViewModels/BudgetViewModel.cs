using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Bütçem (tasarım: Stitch "Bütçem"): toplam bütçe, alınan / siparişte / kalan çubuğu, planlanan ve aylık hedef,
/// kategori bazlı harcama (dokununca kategori bütçesi girilir) ve son harcamalar.
/// Veri cihazdaki kopyadan okunur; ürünler değişince ekran kendiliğinden yenilenir.
/// </summary>
public sealed partial class BudgetViewModel(
    ICoupleService couples,
    IItemService items,
    IDialogService dialogs,
    INavigationService navigation) : BaseViewModel
{
    private Couple? _couple;

    [ObservableProperty]
    public partial string CoupleName { get; set; } = string.Empty;

    // ----- Toplam bütçe -----

    [ObservableProperty]
    public partial string TotalBudgetText { get; set; } = Money.FormatWhole(0);

    [ObservableProperty]
    public partial GridLength BoughtWidth { get; set; } = new(0, GridUnitType.Star);

    [ObservableProperty]
    public partial GridLength OrderedWidth { get; set; } = new(0, GridUnitType.Star);

    [ObservableProperty]
    public partial GridLength FreeWidth { get; set; } = new(1, GridUnitType.Star);

    [ObservableProperty]
    public partial string SpentText { get; set; } = Money.FormatWhole(0);

    [ObservableProperty]
    public partial string RemainingText { get; set; } = Money.FormatWhole(0);

    [ObservableProperty]
    public partial bool IsRemainingNegative { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasOrdered))]
    public partial string? OrderedText { get; set; }

    public bool HasOrdered => OrderedText is not null;

    [ObservableProperty]
    public partial string PlannedText { get; set; } = Money.FormatWhole(0);

    [ObservableProperty]
    public partial string MonthlyTargetText { get; set; } = Money.FormatWhole(0);

    [ObservableProperty]
    public partial string MonthsLeftText { get; set; } = string.Empty;

    // ----- Durum notu: yalnızca biri görünür -----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOverBudget), nameof(IsWithinBudget))]
    public partial string? OverBudgetText { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWithinBudget), nameof(HasBudget))]
    public partial bool IsBudgetMissing { get; set; }

    public bool HasBudget => !IsBudgetMissing;
    public bool IsOverBudget => OverBudgetText is not null;
    public bool IsWithinBudget => !IsOverBudget && !IsBudgetMissing;

    // ----- Listeler -----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCategoriesEmpty))]
    public partial IReadOnlyList<BudgetCategoryRow> Categories { get; set; } = [];

    public bool IsCategoriesEmpty => Categories.Count == 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPurchasesEmpty))]
    public partial IReadOnlyList<ItemRow> RecentPurchases { get; set; } = [];

    public bool IsPurchasesEmpty => RecentPurchases.Count == 0;

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    /// <summary>Sayfa görünürken çağrılır: yerel veriyi gösterir ve değişiklikleri dinler.</summary>
    public async Task OnAppearingAsync()
    {
        items.Changed += OnItemsChanged;
        couples.Changed += OnCoupleChanged;
        _couple = await couples.GetCachedCoupleAsync() ?? _couple;
        await LoadAsync();
    }

    public void OnDisappearing()
    {
        items.Changed -= OnItemsChanged;
        couples.Changed -= OnCoupleChanged;
    }

    /// <summary>Aşağı çekince: çeyiz bilgisini ve ürünleri sunucudan çeker.</summary>
    [RelayCommand]
    private async Task RefreshAsync()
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
            ErrorMessage = Strings.SyncFailed;
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private Task OpenItemAsync(ItemRow row) => navigation.GoToItemAsync(row.Id);

    /// <summary>Kategori satırına dokununca: kategoriye ayrılan bütçeyi sorar (boş = bütçeyi kaldır).</summary>
    [RelayCommand]
    private async Task EditCategoryBudgetAsync(BudgetCategoryRow row)
    {
        if (row.CategoryId is not { } id)
            return;

        var text = await dialogs.PromptAsync(
            Strings.CategoryBudgetTitle,
            string.Format(Strings.CategoryBudgetMessageFormat, row.Name),
            Strings.Save, Strings.Cancel,
            row.Budget is { } b ? Money.FormatPlain(b) : null,
            Keyboard.Numeric);
        if (text is null)
            return;

        if (!MoneyParser.TryParse(text, out var amount))
        {
            ErrorMessage = Strings.BudgetInvalid;
            return;
        }

        try
        {
            ErrorMessage = null;
            await items.SetCategoryBudgetAsync(id, amount > 0 ? amount : null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = ErrorMessages.From(ex);
        }
    }

    private async Task LoadAsync()
    {
        try
        {
            _couple ??= await couples.GetCachedCoupleAsync();
            var categories = await items.GetCategoriesAsync();
            var allItems = await items.GetItemsAsync();
            Rebuild(categories, allItems, DateOnly.FromDateTime(DateTime.Now));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = ErrorMessages.From(ex);
        }
    }

    private void OnItemsChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () => await LoadAsync());

    private void OnCoupleChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            _couple = await couples.GetCachedCoupleAsync() ?? _couple;
            await LoadAsync();
        });

    private void Rebuild(IReadOnlyList<Category> categories, IReadOnlyList<Item> allItems, DateOnly today)
    {
        var couple = _couple ?? new Couple();
        CoupleName = couple.Name;
        var summary = BudgetCalculator.Summarize(couple, allItems, today);
        bool hasBudget = summary.TotalBudget > 0;

        // Çubuk: alınan (mürdüm) · siparişte (kiremit) · kalan
        TotalBudgetText = Money.FormatWhole(summary.TotalBudget);
        var split = BudgetCalculator.Split(summary.TotalBudget, summary.BoughtAmount, summary.OrderedAmount);
        BoughtWidth = new GridLength(split.SpentPercent, GridUnitType.Star);
        OrderedWidth = new GridLength(split.PlannedPercent, GridUnitType.Star);
        FreeWidth = new GridLength(hasBudget ? split.FreePercent : 1, GridUnitType.Star);

        SpentText = Money.FormatWhole(summary.Spent);
        RemainingText = Money.FormatWhole(summary.Remaining);
        IsRemainingNegative = summary.Remaining < 0;
        OrderedText = summary.OrderedAmount > 0
            ? string.Format(Strings.BudgetOrderedFormat, Money.FormatWhole(summary.OrderedAmount))
            : null;
        PlannedText = Money.FormatWhole(summary.Planned);
        MonthlyTargetText = Money.FormatWhole(summary.MonthlyTarget);
        MonthsLeftText = summary.MonthsRemaining > 0
            ? string.Format(Strings.BudgetMonthsLeftFormat, summary.MonthsRemaining)
            : string.Empty;

        IsBudgetMissing = !hasBudget;
        OverBudgetText = hasBudget && summary.IsOverBudget
            ? string.Format(Strings.OverBudgetFormat, Money.FormatWhole(summary.Planned - summary.Remaining))
            : null;

        // Kategori bazlı harcama: bütçesi olmayanlar en büyük harcamaya göre ölçeklenir
        var lines = Journey.CategoryBudgets(categories, allItems);
        decimal fallback = lines.Select(l => l.Spent).DefaultIfEmpty(0m).Max();
        var byId = categories.ToDictionary(c => c.Id);
        Categories = lines
            .Select(l => new BudgetCategoryRow(l.CategoryId is { } id ? byId.GetValueOrDefault(id) : null, l, fallback))
            .ToList();

        RecentPurchases = Journey.RecentPurchases(allItems)
            .Select(i => new ItemRow(i, i.CategoryId is { } id ? byId.GetValueOrDefault(id) : null))
            .ToList();
    }
}
