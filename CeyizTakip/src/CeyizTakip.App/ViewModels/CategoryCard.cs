using CeyizTakip.App.Resources.Strings;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Kategoriler ve Yolculuk ekranlarındaki bir kategori kartı: kapak fotoğrafı (yoksa simge),
/// yüzde, "X alındı / Y kalan" ve ilerleme çubuğu.
/// </summary>
public sealed class CategoryCard
{
    private readonly double _ratio;

    public CategoryCard(Category? category, CategoryOverview overview)
    {
        CategoryId = overview.CategoryId;
        Name = category?.Name ?? Strings.Uncategorized;
        Icon = category?.Icon ?? "📦";
        Photo = CategoryPhotos.For(category?.Name);

        _ratio = overview.Total == 0 ? 0 : (double)overview.Bought / overview.Total;
        int percent = overview.Total == 0 ? 0 : overview.Bought * 100 / overview.Total;   // Completion.Percent ile aynı
        Bought = overview.Bought;
        Total = overview.Total;

        AmountText = Money.FormatWhole(overview.Amount);
        PercentText = string.Format(Strings.PercentFormat, percent);
        ProgressText = string.Format(Strings.CategoryProgressFormat, overview.Bought, overview.Total);
        BoughtText = string.Format(Strings.CategoryBoughtFormat, overview.Bought);
        LeftText = string.Format(Strings.CategoryLeftFormat, overview.Total - overview.Bought);
        CompleteText = string.Format(Strings.CategoryCompleteFormat, percent);
    }

    /// <summary>Kategori kimliği; kategorisiz ürünler kartında boş.</summary>
    public Guid? CategoryId { get; }
    public string Name { get; }
    public string Icon { get; }

    /// <summary>Kategorinin tasarım fotoğrafı (photo_*.webp) ya da null.</summary>
    public string? Photo { get; }
    public bool HasPhoto => Photo is not null;
    public bool HasNoPhoto => Photo is null;

    public int Bought { get; }
    public int Total { get; }

    public string AmountText { get; }
    public string PercentText { get; }
    public string ProgressText { get; }
    public string BoughtText { get; }
    public string LeftText { get; }
    public string CompleteText { get; }

    public bool IsEmpty => Total == 0;
    public bool HasItems => !IsEmpty;
    public bool IsComplete => HasItems && Bought == Total;
    public bool IsOngoing => HasItems && !IsComplete;

    public GridLength DoneWidth => new(_ratio, GridUnitType.Star);
    public GridLength RestWidth => new(1 - _ratio, GridUnitType.Star);
}
