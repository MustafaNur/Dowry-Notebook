using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.Core.Tests;

public class JourneyTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private static Item NewItem(
        ItemStatus status = ItemStatus.ToBuy, Guid? categoryId = null, decimal? est = null, decimal? act = null,
        int qty = 1, int createdDay = 0, DateTimeOffset? boughtAt = null, int updatedDay = 0, bool deleted = false,
        string name = "Ürün") => new()
    {
        Id = Guid.NewGuid(), Name = name, Status = status, CategoryId = categoryId, EstimatedPrice = est,
        ActualPrice = act, Quantity = qty, CreatedAt = T0.AddDays(createdDay), UpdatedAt = T0.AddDays(updatedDay),
        BoughtAt = boughtAt, DeletedAt = deleted ? T0 : null
    };

    private static Category NewCategory(int order, decimal? budget = null, bool deleted = false) => new()
    {
        Id = Guid.NewGuid(), Name = $"K{order}", SortOrder = order, Budget = budget,
        DeletedAt = deleted ? T0 : null
    };

    private static bool Achieved(IReadOnlyList<Milestone> list, MilestoneKind kind)
        => list.Single(m => m.Kind == kind).Achieved;

    // --- Kilometre taşları ---

    [Fact]
    public void Milestones_EmptyList_NoneAchieved()
    {
        var list = Journey.Milestones([]);
        Assert.Equal(6, list.Count);
        Assert.All(list, m => Assert.False(m.Achieved));
        Assert.Null(Journey.LatestMilestone([]));
    }

    [Fact]
    public void Milestones_HalfBought_FirstPieceAnd25And50()
    {
        var kitchen = Guid.NewGuid();
        var items = new[]
        {
            NewItem(ItemStatus.Bought, kitchen), NewItem(ItemStatus.Bought, kitchen),
            NewItem(ItemStatus.ToBuy, kitchen), NewItem(ItemStatus.Ordered, kitchen)
        };
        var list = Journey.Milestones(items);

        Assert.True(Achieved(list, MilestoneKind.FirstPiece));
        Assert.False(Achieved(list, MilestoneKind.FirstCategory));
        Assert.True(Achieved(list, MilestoneKind.Percent25));
        Assert.True(Achieved(list, MilestoneKind.Percent50));
        Assert.False(Achieved(list, MilestoneKind.Percent75));
        Assert.Equal(MilestoneKind.Percent50, Journey.LatestMilestone(items));
    }

    [Fact]
    public void Milestones_OrderedItemIsNotBought()
    {
        var items = new[] { NewItem(ItemStatus.Ordered) };
        Assert.False(Achieved(Journey.Milestones(items), MilestoneKind.FirstPiece));
    }

    [Fact]
    public void Milestones_CategoryFullyBought_FirstCategory()
    {
        var bath = Guid.NewGuid();
        var items = new[]
        {
            NewItem(ItemStatus.Bought, bath),
            NewItem(ItemStatus.ToBuy, Guid.NewGuid()), NewItem(ItemStatus.ToBuy, Guid.NewGuid()),
            NewItem(ItemStatus.ToBuy, Guid.NewGuid()), NewItem(ItemStatus.ToBuy, Guid.NewGuid())
        };
        var list = Journey.Milestones(items);
        Assert.True(Achieved(list, MilestoneKind.FirstCategory));
        Assert.False(Achieved(list, MilestoneKind.Percent25)); // 1/5 = %20
    }

    [Fact]
    public void Milestones_UncategorizedItemsDoNotCompleteACategory()
        => Assert.False(Achieved(Journey.Milestones([NewItem(ItemStatus.Bought)]), MilestoneKind.FirstCategory));

    [Fact]
    public void Milestones_DeletedItemsIgnored()
    {
        var items = new[] { NewItem(ItemStatus.Bought), NewItem(ItemStatus.ToBuy, deleted: true) };
        Assert.True(Achieved(Journey.Milestones(items), MilestoneKind.Percent100));
    }

    // --- Son eklenenler ---

    [Fact]
    public void RecentlyAdded_NewestFirst_SkipsDeleted()
    {
        var items = new[]
        {
            NewItem(name: "Eski", createdDay: 1), NewItem(name: "Yeni", createdDay: 5),
            NewItem(name: "Silinmiş", createdDay: 9, deleted: true), NewItem(name: "Orta", createdDay: 3)
        };
        Assert.Equal(["Yeni", "Orta"], Journey.RecentlyAdded(items).Select(i => i.Name));
    }

    // --- Son harcamalar ---

    [Fact]
    public void RecentPurchases_OnlyBought_ByBoughtAtThenUpdatedAt()
    {
        var items = new[]
        {
            NewItem(ItemStatus.Bought, name: "A", boughtAt: T0.AddDays(2)),
            NewItem(ItemStatus.Bought, name: "B", updatedDay: 4),        // alınma zamanı yok → güncellenme
            NewItem(ItemStatus.Ordered, name: "Sipariş", updatedDay: 9),
            NewItem(ItemStatus.ToBuy, name: "Alınacak", updatedDay: 9),
            NewItem(ItemStatus.Bought, name: "C", boughtAt: T0.AddDays(6))
        };
        Assert.Equal(["C", "B", "A"], Journey.RecentPurchases(items).Select(i => i.Name));
    }

    // --- Kategori bütçesi ---

    [Fact]
    public void CategoryBudgets_SpentIncludesOrdered_KeepsOrderAndEmptyCategories()
    {
        var kitchen = NewCategory(1, budget: 1000m);
        var bedroom = NewCategory(2);
        var removed = NewCategory(3, deleted: true);
        var items = new[]
        {
            NewItem(ItemStatus.Bought, kitchen.Id, est: 100m, act: 120m, qty: 2),  // 240
            NewItem(ItemStatus.Ordered, kitchen.Id, est: 300m),                    // 300
            NewItem(ItemStatus.ToBuy, kitchen.Id, est: 999m),                      // sayılmaz
            NewItem(ItemStatus.Bought, removed.Id, act: 50m),                      // kategorisiz
            NewItem(ItemStatus.Bought, act: 25m)                                   // kategorisiz
        };

        var lines = Journey.CategoryBudgets([bedroom, removed, kitchen], items);

        Assert.Equal(3, lines.Count);
        Assert.Equal(new CategoryBudgetLine(kitchen.Id, 540m, 1000m), lines[0]);
        Assert.Equal(new CategoryBudgetLine(bedroom.Id, 0m, null), lines[1]);
        Assert.Equal(new CategoryBudgetLine(null, 75m, null), lines[2]);
    }

    [Fact]
    public void CategoryBudgets_UncategorizedWithoutSpending_NoExtraRow()
        => Assert.Single(Journey.CategoryBudgets([NewCategory(1)], [NewItem(ItemStatus.ToBuy, est: 10m)]));

    [Fact]
    public void CategoryBudgetLine_IsOver()
    {
        Assert.True(new CategoryBudgetLine(null, 101m, 100m).IsOver);
        Assert.False(new CategoryBudgetLine(null, 100m, 100m).IsOver);
        Assert.False(new CategoryBudgetLine(null, 500m, null).IsOver);
    }

    [Theory]
    [InlineData(250.0, 1000.0, 5000.0, 0.25)]   // bütçe var → bütçeye göre
    [InlineData(1500.0, 1000.0, 5000.0, 1.0)]   // bütçe aşıldı → taşmaz
    [InlineData(250.0, null, 1000.0, 0.25)]   // bütçe yok → ölçeğe göre
    [InlineData(250.0, 0.0, 1000.0, 0.25)]      // bütçe 0 → ölçeğe göre
    [InlineData(250.0, null, 0.0, 0.0)]       // ölçek yok
    public void BarFraction(double spent, double? budget, double scale, double expected)
    {
        var line = new CategoryBudgetLine(null, (decimal)spent, budget is { } b ? (decimal)b : null);
        Assert.Equal(expected, Journey.BarFraction(line, (decimal)scale), 3);
    }
}
