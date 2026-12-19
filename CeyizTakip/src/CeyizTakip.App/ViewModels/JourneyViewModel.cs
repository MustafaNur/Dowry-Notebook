using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>Kilometre taşı rozeti: "İlk Parça", "%50" … Kazanılmadıysa soluk görünür.</summary>
public sealed record MilestoneBadge(string Title, bool Achieved)
{
    public bool NotAchieved => !Achieved;
}

/// <summary>
/// "Benim Çeyiz Yolculuğum" (tasarım: Stitch "Benim Çeyiz Yolculuğum"): genel ilerleme, kilometre taşları,
/// tamamlanan / devam eden / boş kategoriler. Ana sayfadaki "Yolculuğu Aç" ile sekmelerin üstüne açılır.
/// </summary>
public sealed partial class JourneyViewModel(IItemService items, INavigationService navigation) : BaseViewModel
{
    [ObservableProperty]
    public partial string PercentText { get; set; } = string.Format(Strings.PercentFormat, 0);

    [ObservableProperty]
    public partial GridLength DoneWidth { get; set; } = new(0, GridUnitType.Star);

    [ObservableProperty]
    public partial GridLength RestWidth { get; set; } = new(1, GridUnitType.Star);

    [ObservableProperty]
    public partial int TotalCount { get; set; }

    [ObservableProperty]
    public partial int BoughtCount { get; set; }

    [ObservableProperty]
    public partial int RemainingCount { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMilestone))]
    public partial string? MilestoneTitle { get; set; }

    [ObservableProperty]
    public partial string? MilestoneText { get; set; }

    public bool HasMilestone => MilestoneTitle is not null;

    [ObservableProperty]
    public partial IReadOnlyList<MilestoneBadge> Badges { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCompleted))]
    public partial IReadOnlyList<CategoryCard> Completed { get; set; } = [];

    public bool HasCompleted => Completed.Count > 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasOngoing))]
    public partial IReadOnlyList<CategoryCard> Ongoing { get; set; } = [];

    public bool HasOngoing => Ongoing.Count > 0;

    public async Task OnAppearingAsync()
    {
        items.Changed += OnItemsChanged;
        await LoadAsync();
    }

    public void OnDisappearing() => items.Changed -= OnItemsChanged;

    [RelayCommand]
    private Task GoBackAsync() => navigation.GoBackAsync();

    [RelayCommand]
    private Task OpenCategoriesAsync() => navigation.GoToCategoriesAsync();

    [RelayCommand]
    private Task OpenCategoryAsync(CategoryCard card) => navigation.GoToListsAsync(card.CategoryId ?? Guid.Empty);

    [RelayCommand]
    private Task AddItemAsync() => navigation.GoToItemAsync(null);

    private void OnItemsChanged(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(async () => await LoadAsync());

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

    private void Rebuild(IReadOnlyList<Category> categories, IReadOnlyList<Item> allItems)
    {
        var completion = BudgetCalculator.CompletionOf(allItems);
        double ratio = completion.Total == 0 ? 0 : (double)completion.Bought / completion.Total;
        PercentText = string.Format(Strings.PercentFormat, completion.Percent);
        DoneWidth = new GridLength(ratio, GridUnitType.Star);
        RestWidth = new GridLength(1 - ratio, GridUnitType.Star);
        TotalCount = completion.Total;
        BoughtCount = completion.Bought;
        RemainingCount = completion.Total - completion.Bought;

        var byId = categories.ToDictionary(c => c.Id);
        var cards = BudgetCalculator.Overview(categories, allItems)
            .Select(o => new CategoryCard(o.CategoryId is { } id ? byId[id] : null, o))
            .ToList();
        Completed = cards.Where(c => c.IsComplete).ToList();
        // Devam edenler ve henüz ürünü olmayanlar aynı bölümde (boşlar kesikli çizgiyle, en sonda)
        Ongoing = cards.Where(c => !c.IsComplete).OrderBy(c => c.IsEmpty).ToList();

        Badges = Journey.Milestones(allItems)
            .Select(m => new MilestoneBadge(BadgeTitle(m.Kind), m.Achieved))
            .ToList();

        (MilestoneTitle, MilestoneText) = Journey.LatestMilestone(allItems) switch
        {
            MilestoneKind.FirstPiece => (Strings.MilestoneFirstPieceTitle, Strings.MilestoneFirstPieceText),
            MilestoneKind.FirstCategory => (Strings.MilestoneFirstCategoryTitle,
                string.Format(Strings.MilestoneFirstCategoryTextFormat, Completed.FirstOrDefault()?.Name ?? string.Empty)),
            MilestoneKind.Percent25 => (Strings.Milestone25Title, Strings.MilestoneProgressText),
            MilestoneKind.Percent50 => (Strings.Milestone50Title, Strings.MilestoneProgressText),
            MilestoneKind.Percent75 => (Strings.Milestone75Title, Strings.MilestoneProgressText),
            MilestoneKind.Percent100 => (Strings.Milestone100Title, Strings.Milestone100Text),
            _ => ((string?)null, (string?)null)
        };
    }

    private static string BadgeTitle(MilestoneKind kind) => kind switch
    {
        MilestoneKind.FirstPiece => Strings.MilestoneFirstPiece,
        MilestoneKind.FirstCategory => Strings.MilestoneFirstCategory,
        MilestoneKind.Percent25 => string.Format(Strings.PercentFormat, 25),
        MilestoneKind.Percent50 => string.Format(Strings.PercentFormat, 50),
        MilestoneKind.Percent75 => string.Format(Strings.PercentFormat, 75),
        _ => string.Format(Strings.PercentFormat, 100)
    };
}
