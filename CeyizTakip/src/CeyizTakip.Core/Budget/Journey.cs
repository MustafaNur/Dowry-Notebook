using CeyizTakip.Core.Models;

namespace CeyizTakip.Core.Budget;

/// <summary>Yolculuk sayfasındaki kilometre taşları (rozetler), tasarımdaki sırayla.</summary>
public enum MilestoneKind
{
    /// <summary>İlk ürün alındı.</summary>
    FirstPiece,
    /// <summary>Bir kategorinin bütün ürünleri alındı.</summary>
    FirstCategory,
    Percent25,
    Percent50,
    Percent75,
    Percent100
}

public sealed record Milestone(MilestoneKind Kind, bool Achieved);

/// <summary>Bir kategorinin bütçe satırı: harcanan (alınan + siparişte) ve ayrılan bütçe.</summary>
public sealed record CategoryBudgetLine(Guid? CategoryId, decimal Spent, decimal? Budget)
{
    /// <summary>Kategori bütçesi aşıldı mı? Bütçe girilmemişse false.</summary>
    public bool IsOver => Budget is { } b && Spent > b;
}

/// <summary>
/// Yolculuk, ana sayfa ve bütçe ekranındaki "son …" listeleri ile kilometre taşları.
/// Silinmiş ürünler ve kategoriler hesaba katılmaz.
/// </summary>
public static class Journey
{
    /// <summary>
    /// Kilometre taşları. Yüzdeler <see cref="BudgetCalculator.CompletionOf"/> ile aynı hesaptır
    /// (alınan ürün sayısı / toplam ürün sayısı; siparişteki ürün alınmış sayılmaz).
    /// </summary>
    public static IReadOnlyList<Milestone> Milestones(IEnumerable<Item> items)
    {
        var list = Active(items).ToList();
        var completion = BudgetCalculator.CompletionOf(list);
        bool anyBought = completion.Bought > 0;
        bool categoryDone = list
            .Where(i => i.CategoryId is not null)
            .GroupBy(i => i.CategoryId)
            .Any(g => g.All(i => i.Status == ItemStatus.Bought));
        int p = completion.Percent;

        return
        [
            new(MilestoneKind.FirstPiece, anyBought),
            new(MilestoneKind.FirstCategory, categoryDone),
            new(MilestoneKind.Percent25, p >= 25),
            new(MilestoneKind.Percent50, p >= 50),
            new(MilestoneKind.Percent75, p >= 75),
            new(MilestoneKind.Percent100, list.Count > 0 && p >= 100)
        ];
    }

    /// <summary>Ulaşılmış en son kilometre taşı (yoksa null). Tasarımdaki "yarısını tamamladın!" kartı için.</summary>
    public static MilestoneKind? LatestMilestone(IEnumerable<Item> items)
        => Milestones(items).LastOrDefault(m => m.Achieved)?.Kind;

    /// <summary>En son eklenen ürünler (yeniden eskiye).</summary>
    public static IReadOnlyList<Item> RecentlyAdded(IEnumerable<Item> items, int count = 2)
        => Active(items)
            .OrderByDescending(i => i.CreatedAt)
            .Take(count)
            .ToList();

    /// <summary>
    /// Son harcamalar: alınan ürünler, alınma zamanına göre yeniden eskiye.
    /// Alınma zamanı bilinmiyorsa son güncellenme zamanı kullanılır.
    /// </summary>
    public static IReadOnlyList<Item> RecentPurchases(IEnumerable<Item> items, int count = 5)
        => Active(items)
            .Where(i => i.Status == ItemStatus.Bought)
            .OrderByDescending(i => i.BoughtAt ?? i.UpdatedAt)
            .Take(count)
            .ToList();

    /// <summary>
    /// Bütçe ekranındaki kategori satırları: silinmemiş her kategori sıra numarasına göre
    /// (ürünü ya da bütçesi olmasa da), en sonda varsa kategorisiz ürünlerin harcaması.
    /// Harcanan = alınan + siparişteki ürünler (<see cref="BudgetCalculator.Spent"/>).
    /// </summary>
    public static IReadOnlyList<CategoryBudgetLine> CategoryBudgets(
        IEnumerable<Category> categories, IEnumerable<Item> items)
    {
        var known = categories.Where(c => !c.IsDeleted).OrderBy(c => c.SortOrder).ToList();
        var knownIds = known.Select(c => c.Id).ToHashSet();
        var spentBy = Active(items)
            .GroupBy(i => i.CategoryId is { } id && knownIds.Contains(id) ? id : Guid.Empty)
            .ToDictionary(g => g.Key, g => BudgetCalculator.Spent(g));

        var result = known
            .Select(c => new CategoryBudgetLine(c.Id, spentBy.GetValueOrDefault(c.Id), c.Budget))
            .ToList();
        if (spentBy.TryGetValue(Guid.Empty, out var uncategorized) && uncategorized > 0)
            result.Add(new CategoryBudgetLine(null, uncategorized, null));
        return result;
    }

    /// <summary>
    /// Çubuğun dolu oranı (0–1). Kategori bütçesi varsa harcanan / bütçe;
    /// yoksa harcanan / <paramref name="fallbackScale"/> (ör. en büyük kategori harcaması). Taşmaz.
    /// </summary>
    public static double BarFraction(CategoryBudgetLine line, decimal fallbackScale)
    {
        decimal whole = line.Budget is { } b and > 0 ? b : fallbackScale;
        if (whole <= 0) return 0;
        return (double)Math.Clamp(line.Spent / whole, 0m, 1m);
    }

    private static IEnumerable<Item> Active(IEnumerable<Item> items) => items.Where(i => !i.IsDeleted);
}
