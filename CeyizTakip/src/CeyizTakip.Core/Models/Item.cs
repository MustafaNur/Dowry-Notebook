namespace CeyizTakip.Core.Models;

/// <summary>Çeyiz ürünü. Fiyatlar TL ve birim fiyattır (adet ile çarpılır).</summary>
public class Item
{
    public Guid Id { get; set; }
    public Guid CoupleId { get; set; }
    public Guid? CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;

    /// <summary>Tahmini birim fiyat.</summary>
    public decimal? EstimatedPrice { get; set; }
    /// <summary>Gerçek (ödenen) birim fiyat.</summary>
    public decimal? ActualPrice { get; set; }

    public ItemStatus Status { get; set; } = ItemStatus.ToBuy;
    public ItemPriority Priority { get; set; } = ItemPriority.Normal;
    /// <summary>En geç ne zamana alınmalı (boş olabilir).</summary>
    public DateOnly? NeededBy { get; set; }
    public string? Note { get; set; }
    /// <summary>Alındı olarak işaretlendiği an (UTC). Alındı değilse boş.</summary>
    public DateTimeOffset? BoughtAt { get; set; }
    /// <summary>Kullanıcının eklediği fotoğrafın Storage yolu (bkz. <see cref="ItemPhotoPath"/>). Boşsa fotoğraf yok.</summary>
    public string? PhotoPath { get; set; }

    /// <summary>
    /// Durumu değiştirir ve alınma zamanını buna göre ayarlar:
    /// Alındı'ya geçince <paramref name="now"/> yazılır, Alındı'dan çıkınca boşaltılır.
    /// </summary>
    public void SetStatus(ItemStatus status, DateTimeOffset now)
    {
        if (status == ItemStatus.Bought && Status != ItemStatus.Bought)
            BoughtAt = now;
        else if (status != ItemStatus.Bought)
            BoughtAt = null;
        Status = status;
    }

    /// <summary>Listedeki daireye dokununca: Alındı → Alınacak; Alınacak ya da Siparişte → Alındı.</summary>
    public void ToggleBought(DateTimeOffset now)
        => SetStatus(Status == ItemStatus.Bought ? ItemStatus.ToBuy : ItemStatus.Bought, now);

    public Guid CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>Doluysa ürün silinmiştir (yumuşak silme).</summary>
    public DateTimeOffset? DeletedAt { get; set; }

    public bool IsDeleted => DeletedAt is not null;
}
