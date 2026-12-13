using CeyizTakip.App.Resources.Strings;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.App.ViewModels;

/// <summary>Kategoriler ekranındaki kart: ad, tutar, ilerleme çubuğu ve "12 / 18 alındı".</summary>
public sealed class CategoryCard(string name, CategoryOverview overview)
{
    private readonly double _ratio = overview.Total == 0 ? 0 : (double)overview.Bought / overview.Total;

    /// <summary>Kategori kimliği; kategorisiz ürünler kartında boş.</summary>
    public Guid? CategoryId { get; } = overview.CategoryId;
    public string Name { get; } = name;
    public string AmountText { get; } = Money.FormatWhole(overview.Amount);
    public string ProgressText { get; } = string.Format(Strings.CategoryProgressFormat, overview.Bought, overview.Total);

    public bool IsEmpty => overview.Total == 0;
    public bool HasItems => !IsEmpty;
    public bool IsComplete => HasItems && overview.Bought == overview.Total;

    public GridLength DoneWidth => new(_ratio, GridUnitType.Star);
    public GridLength RestWidth => new(1 - _ratio, GridUnitType.Star);
}
