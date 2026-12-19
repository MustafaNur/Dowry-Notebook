using CeyizTakip.App.Resources.Strings;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Bütçem'deki "Kategori Bazlı Harcama" satırı: ad, "harcanan / bütçe" ve adaçayı çubuk
/// (kategori bütçesi aşıldıysa kırmızı). Bütçesi olmayan kategoride çubuk en büyük harcamaya göre ölçeklenir.
/// </summary>
public sealed class BudgetCategoryRow
{
    public BudgetCategoryRow(Category? category, CategoryBudgetLine line, decimal fallbackScale)
    {
        CategoryId = line.CategoryId;
        Name = category?.Name ?? Strings.Uncategorized;
        Budget = line.Budget;
        IsOver = line.IsOver;
        AmountText = line.Budget is { } budget and > 0
            ? string.Format(Strings.BudgetSpentOfFormat, Money.FormatWhole(line.Spent), Money.FormatWhole(budget))
            : Money.FormatWhole(line.Spent);

        double fraction = Journey.BarFraction(line, fallbackScale);
        DoneWidth = new GridLength(fraction, GridUnitType.Star);
        RestWidth = new GridLength(1 - fraction, GridUnitType.Star);
    }

    /// <summary>Kategori kimliği; kategorisiz harcama satırında boş (bütçe verilemez).</summary>
    public Guid? CategoryId { get; }
    public string Name { get; }
    public decimal? Budget { get; }
    public bool IsOver { get; }
    public string AmountText { get; }
    public GridLength DoneWidth { get; }
    public GridLength RestWidth { get; }
}
