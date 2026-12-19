using System.Globalization;
using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Bir ürünün gösterime hazır hâli: liste satırı, ana sayfadaki "Öncelikli Eksikler" ve "Son Eklenenler",
/// bütçedeki "Son Harcamalar". Fotoğraf: ürünün kendi fotoğrafı (cihazdaysa), yoksa kategorinin tasarım fotoğrafı, o da yoksa simge.
/// </summary>
public sealed class ItemRow
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    public ItemRow(Item item, Category? category, bool isUrgent = false)
    {
        Id = item.Id;
        Name = item.Name;
        Status = item.Status;
        Priority = item.Priority;
        IsUrgent = isUrgent;

        CategoryName = category?.Name ?? Strings.Uncategorized;
        Photo = PhotoStore.CachedFile(item.PhotoPath) ?? CategoryPhotos.For(category?.Name);
        Icon = category?.Icon ?? "📦";

        // Alındıysa ödenen (yoksa tahmini), değilse tahmini toplam fiyat
        var unit = IsBought || IsOrdered ? item.ActualPrice ?? item.EstimatedPrice : item.EstimatedPrice;
        PriceText = unit is { } price ? Money.FormatWhole(price * item.Quantity) : string.Empty;

        var boughtDate = item.BoughtAt?.ToLocalTime().ToString("d MMMM", Turkish);
        BoughtText = boughtDate is null ? Strings.StatusBought : string.Format(Strings.BoughtOnFormat, boughtDate);
        PurchaseMetaText = boughtDate is null ? CategoryName : $"{CategoryName} • {boughtDate}";

        var meta = string.Format(Strings.ItemMetaFormat, CategoryName, item.Quantity);
        MetaText = item.NeededBy is { } date && !IsBought
            ? $"{meta} • {string.Format(Strings.NeededByFormat, date.ToString("d MMMM", Turkish))}"
            : meta;
    }

    public Guid Id { get; }
    public string Name { get; }
    public ItemStatus Status { get; }
    public ItemPriority Priority { get; }

    public bool IsBought => Status == ItemStatus.Bought;
    public bool IsOrdered => Status == ItemStatus.Ordered;
    public bool IsNotBought => !IsBought;

    /// <summary>Düğüne 30 günden az kaldı ve ürün yüksek öncelikli (ana sayfada vurgulanır).</summary>
    public bool IsUrgent { get; }

    public string CategoryName { get; }

    /// <summary>Ürün fotoğrafının cihazdaki dosyası, kategori fotoğrafı (photo_*.webp) ya da null.</summary>
    public string? Photo { get; }
    public bool HasPhoto => Photo is not null;
    public bool HasNoPhoto => Photo is null;
    public string Icon { get; }

    public string PriceText { get; }
    public bool HasPrice => PriceText.Length > 0;

    /// <summary>Dairenin içindeki işaret.</summary>
    public string CheckMark => IsBought ? "✓" : string.Empty;

    /// <summary>Durum yazısı (rozetin yanında): "Alınacak" ya da "Siparişte".</summary>
    public string StatusText => IsOrdered ? Strings.StatusOrdered : Strings.StatusToBuy;

    /// <summary>"Alındı • 8 Ekim" (alınma tarihi bilinmiyorsa "Alındı").</summary>
    public string BoughtText { get; }

    /// <summary>Öncelik rozeti: Yüksek (kiremit) · Normal (yulaf) · Düşük (çerçeve).</summary>
    public string PriorityText => Priority switch
    {
        ItemPriority.High => Strings.PriorityHigh,
        ItemPriority.Low => Strings.PriorityLow,
        _ => Strings.PriorityNormal
    };

    public bool IsHighPriority => Priority == ItemPriority.High;
    public bool IsNormalPriority => Priority == ItemPriority.Normal;
    public bool IsLowPriority => Priority == ItemPriority.Low;

    /// <summary>Adın altındaki satır: "Mutfak • 1 adet" (+ son tarih).</summary>
    public string MetaText { get; }

    /// <summary>Son harcamalarda adın altındaki satır: "Mutfak • 8 Ekim".</summary>
    public string PurchaseMetaText { get; }
}
