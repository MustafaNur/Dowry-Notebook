using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.Core.Tests;

/// <summary>Siparişte durumu, alınma zamanı ve bunların bütçeye etkisi.</summary>
public class ItemStatusTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void SetStatus_ToBought_StampsBoughtAt()
    {
        var item = new Item();
        item.SetStatus(ItemStatus.Bought, Now);
        Assert.Equal(ItemStatus.Bought, item.Status);
        Assert.Equal(Now, item.BoughtAt);
    }

    [Fact]
    public void SetStatus_AlreadyBought_KeepsOriginalBoughtAt()
    {
        var item = new Item();
        item.SetStatus(ItemStatus.Bought, Now);
        item.SetStatus(ItemStatus.Bought, Now.AddDays(3));
        Assert.Equal(Now, item.BoughtAt);
    }

    [Theory]
    [InlineData(ItemStatus.ToBuy)]
    [InlineData(ItemStatus.Ordered)]
    public void SetStatus_LeavingBought_ClearsBoughtAt(ItemStatus next)
    {
        var item = new Item();
        item.SetStatus(ItemStatus.Bought, Now);
        item.SetStatus(next, Now);
        Assert.Equal(next, item.Status);
        Assert.Null(item.BoughtAt);
    }

    [Theory]
    [InlineData(ItemStatus.ToBuy, ItemStatus.Bought)]
    [InlineData(ItemStatus.Ordered, ItemStatus.Bought)]
    [InlineData(ItemStatus.Bought, ItemStatus.ToBuy)]
    public void ToggleBought(ItemStatus from, ItemStatus expected)
    {
        var item = new Item { Status = from };
        item.ToggleBought(Now);
        Assert.Equal(expected, item.Status);
    }

    [Fact]
    public void DbValues_Ordered()
    {
        Assert.Equal("ordered", ItemStatus.Ordered.ToDb());
        Assert.Equal(ItemStatus.Ordered, DbValues.ParseStatus("ordered"));
    }

    // --- Bütçe ---

    private static Item Priced(ItemStatus status, decimal? est, decimal? act = null, int qty = 1)
        => new() { Status = status, EstimatedPrice = est, ActualPrice = act, Quantity = qty };

    [Fact]
    public void Spent_IncludesOrdered_PlannedDoesNot()
    {
        var items = new[]
        {
            Priced(ItemStatus.Bought, 100m, 90m),           // 90
            Priced(ItemStatus.Ordered, 200m, qty: 2),       // 400 (gerçek yok → tahmini)
            Priced(ItemStatus.Ordered, 50m, 60m),           // 60
            Priced(ItemStatus.ToBuy, 1000m)                 // planlanan
        };

        Assert.Equal(550m, BudgetCalculator.Spent(items));
        Assert.Equal(90m, BudgetCalculator.BoughtAmount(items));
        Assert.Equal(460m, BudgetCalculator.OrderedAmount(items));
        Assert.Equal(1000m, BudgetCalculator.Planned(items));
    }

    [Fact]
    public void Summarize_SplitsBoughtAndOrdered()
    {
        var couple = new Couple { TotalBudget = 10_000m };
        var items = new[] { Priced(ItemStatus.Bought, 1000m), Priced(ItemStatus.Ordered, 500m) };

        var s = BudgetCalculator.Summarize(couple, items, new DateOnly(2026, 12, 19));

        Assert.Equal(1500m, s.Spent);
        Assert.Equal(1000m, s.BoughtAmount);
        Assert.Equal(500m, s.OrderedAmount);
        Assert.Equal(8500m, s.Remaining);
    }

    [Fact]
    public void Completion_OrderedCountsInTotalNotBought()
    {
        var c = BudgetCalculator.CompletionOf([Priced(ItemStatus.Bought, null), Priced(ItemStatus.Ordered, null)]);
        Assert.Equal(1, c.Bought);
        Assert.Equal(2, c.Total);
    }
}
