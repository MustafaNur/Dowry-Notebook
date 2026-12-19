namespace CeyizTakip.Core.Models;

/// <summary>Ürünün durumu. Veritabanında 'to_buy' | 'ordered' | 'bought'.</summary>
public enum ItemStatus
{
    ToBuy,
    /// <summary>Siparişte: parası ayrıldı (bütçede harcanana sayılır), henüz gelmedi (tamamlanmaya sayılmaz).</summary>
    Ordered,
    Bought
}

/// <summary>Ürünün önceliği. Veritabanında 'high' | 'normal' | 'low'.</summary>
public enum ItemPriority
{
    High,
    Normal,
    Low
}

/// <summary>Çiftteki rol. Veritabanında 'owner' | 'partner'.</summary>
public enum MemberRole
{
    Owner,
    Partner
}
