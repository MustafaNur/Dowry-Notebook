using CeyizTakip.App.Resources.Strings;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.App.ViewModels;

/// <summary>Ana sayfadaki "Kategori yolculuğu" satırı: ad, ilerleme çubuğu, alınan / kalan.</summary>
public sealed class CategoryTile(string icon, string name, CategoryProgress progress)
{
    private readonly double _ratio = progress.Total == 0 ? 0 : (double)progress.Bought / progress.Total;

    public string Icon { get; } = icon;
    public string Name { get; } = name;
    public string CountText { get; } = string.Format(Strings.CategoryCountFormat, progress.Bought, progress.Total);
    public bool IsComplete { get; } = progress.Total > 0 && progress.Bought == progress.Total;

    /// <summary>Kategoride hiç ürün yok: kesik çizgili boş satır gösterilir.</summary>
    public bool IsEmpty => progress.Total == 0;
    public bool HasItems => !IsEmpty;
    public bool IsInProgress => HasItems && !IsComplete;

    public int Percent => (int)Math.Round(_ratio * 100, MidpointRounding.AwayFromZero);
    public string PercentText => string.Format(Strings.PercentFormat, Percent);
    public string CompleteText => string.Format(Strings.CategoryCompleteFormat, Percent);
    public string BoughtText => string.Format(Strings.CategoryBoughtFormat, progress.Bought);
    public string RemainingText => string.Format(Strings.CategoryRemainingFormat, progress.Total - progress.Bought);

    public GridLength DoneWidth => new(_ratio, GridUnitType.Star);
    public GridLength RestWidth => new(1 - _ratio, GridUnitType.Star);
}

/// <summary>Ana sayfadaki öne çıkan alınacak satırı.</summary>
public sealed class FeaturedRow
{
    public FeaturedRow(FeaturedItem featured, string icon, DateOnly today)
    {
        var item = featured.Item;
        Id = item.Id;
        Name = item.Name;
        Icon = icon;
        IsUrgent = featured.IsUrgent;

        var price = item.EstimatedPrice is { } p ? Money.FormatWhole(p * item.Quantity) : null;
        var quantity = item.Quantity > 1 ? $"×{item.Quantity}" : null;
        Details = string.Join(" · ", new[] { price, quantity }.Where(s => s is not null));

        // Rozet: son tarih varsa kalan gün (altın), yoksa öncelik (gül).
        if (item.NeededBy is { } date)
        {
            int days = BudgetCalculator.DaysUntilWedding(date, today);
            BadgeText = days switch
            {
                < 0 => Strings.ItemOverdue,
                0 => Strings.ItemDueToday,
                _ => string.Format(Strings.ItemDaysLeftFormat, days)
            };
            IsDateBadge = true;
        }
        else if (IsUrgent)
        {
            BadgeText = Strings.UrgentBadge;
        }
        else if (item.Priority == ItemPriority.High)
        {
            BadgeText = Strings.PriorityHighBadge;
        }
    }

    public Guid Id { get; }
    public string Name { get; }
    public string Icon { get; }
    public string Details { get; }
    public bool HasDetails => Details.Length > 0;

    /// <summary>Düğüne 30 günden az kaldı ve ürün yüksek öncelikli: kart vurgulanır.</summary>
    public bool IsUrgent { get; }

    public string? BadgeText { get; }
    public bool HasBadge => BadgeText is not null;

    /// <summary>Rozet tarih rozeti mi (altın) yoksa öncelik rozeti mi (gül)?</summary>
    public bool IsDateBadge { get; }
    public bool IsPriorityBadge => HasBadge && !IsDateBadge;
}
