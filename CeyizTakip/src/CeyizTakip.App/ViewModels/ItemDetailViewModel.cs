using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>Seçim kutusunda bir kategori. Picker metni ToString'den alır. Photo/Icon üstteki görsel içindir.</summary>
public sealed record CategoryOption(Guid? Id, string Title, string? Photo = null, string Icon = "📦")
{
    public override string ToString() => Title;
}

/// <summary>Seçim kutusunda bir öncelik.</summary>
public sealed record PriorityOption(ItemPriority Value, string Title)
{
    public override string ToString() => Title;
}

/// <summary>
/// Ürün detayı: yeni ürün ekleme, düzenleme ve silme.
/// Açılırken "id" parametresi gelirse düzenleme, gelmezse yeni ürün.
/// </summary>
public sealed partial class ItemDetailViewModel(
    IItemService items,
    INavigationService navigation,
    IDialogService dialogs,
    IPhotoService photos) : BaseViewModel, IQueryAttributable
{
    private Item? _original;

    /// <summary>Yeni ürünün id'si: fotoğraf yolu kaydetmeden önce gerektiği için burada üretilir.</summary>
    private Guid _newItemId = Guid.NewGuid();

    /// <summary>Bu ekranda seçilip henüz kaydedilmemiş fotoğraf (değiştirilirse cihazdan silinir).</summary>
    private string? _unsavedPhoto;

    public IReadOnlyList<PriorityOption> Priorities { get; } =
    [
        new(ItemPriority.High, Strings.PriorityHigh),
        new(ItemPriority.Normal, Strings.PriorityNormal),
        new(ItemPriority.Low, Strings.PriorityLow)
    ];

    [ObservableProperty]
    public partial IReadOnlyList<CategoryOption> Categories { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsExisting))]
    public partial bool IsNew { get; set; } = true;

    public bool IsExisting => !IsNew;

    [ObservableProperty]
    public partial string PageTitle { get; set; } = Strings.NewItemTitle;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial CategoryOption? SelectedCategory { get; set; }

    [ObservableProperty]
    public partial double Quantity { get; set; } = 1;   // Stepper double ister; kaydederken int'e çevrilir

    [ObservableProperty]
    public partial string EstimatedPriceText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ActualPriceText { get; set; } = string.Empty;

    /// <summary>Alınacak · Siparişte · Alındı.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsToBuy), nameof(IsOrdered), nameof(IsBought), nameof(ShowActualPrice), nameof(ShowBoughtBadge))]
    public partial ItemStatus Status { get; set; }

    public bool IsToBuy => Status == ItemStatus.ToBuy;
    public bool IsOrdered => Status == ItemStatus.Ordered;
    public bool IsBought => Status == ItemStatus.Bought;

    /// <summary>Ödenen fiyat siparişte ve alındıda sorulur.</summary>
    public bool ShowActualPrice => !IsToBuy;

    /// <summary>"Alındı • 8 Ekim" rozeti: kayıtlı ürün zaten alınmışsa.</summary>
    public bool ShowBoughtBadge => IsBought && BoughtText is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowBoughtBadge))]
    public partial string? BoughtText { get; set; }

    /// <summary>Ürünün fotoğrafı (Storage yolu). Boşsa üstte kategori görseli gösterilir.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeroPhoto), nameof(HasHeroPhoto), nameof(HasNoHeroPhoto), nameof(HasUserPhoto), nameof(PhotoButtonText))]
    public partial string? PhotoPath { get; set; }

    public bool HasUserPhoto => PhotoPath is not null;
    public string PhotoButtonText => HasUserPhoto ? Strings.PhotoChange : Strings.PhotoAdd;

    /// <summary>Üstteki görsel: ürünün fotoğrafı, yoksa seçili kategorinin fotoğrafı, o da yoksa simgesi.</summary>
    public string? HeroPhoto => PhotoStore.CachedFile(PhotoPath) ?? SelectedCategory?.Photo;
    public bool HasHeroPhoto => HeroPhoto is not null;
    public bool HasNoHeroPhoto => HeroPhoto is null;
    public string HeroIcon => SelectedCategory?.Icon ?? "📦";

    partial void OnSelectedCategoryChanged(CategoryOption? value)
    {
        OnPropertyChanged(nameof(HeroPhoto));
        OnPropertyChanged(nameof(HasHeroPhoto));
        OnPropertyChanged(nameof(HasNoHeroPhoto));
        OnPropertyChanged(nameof(HeroIcon));
    }

    [RelayCommand]
    private Task ChoosePhotoAsync() => RunAsync(async () =>
    {
        var choice = await dialogs.ChooseAsync(Strings.PhotoPickTitle, Strings.Cancel,
            HasUserPhoto ? Strings.PhotoRemove : null,
            Strings.PhotoFromCamera, Strings.PhotoFromGallery);
        if (choice is null)
            return;

        if (choice == Strings.PhotoRemove)
        {
            ReplaceUnsavedPhoto(null);
            PhotoPath = null;
            return;
        }

        var source = choice == Strings.PhotoFromCamera ? PhotoSource.Camera : PhotoSource.Gallery;
        var path = await photos.TakeAsync(source, _original?.Id ?? _newItemId);
        if (path is null)
            return;   // vazgeçildi

        ReplaceUnsavedPhoto(path);
        PhotoPath = path;
    });

    /// <summary>Kaydedilmemiş önceki seçimi cihazdan siler (kayıtlı fotoğrafa dokunmaz; onu kaydetme işi halleder).</summary>
    private void ReplaceUnsavedPhoto(string? next)
    {
        if (_unsavedPhoto is { } old && old != next && File.Exists(PhotoStore.LocalFile(old)))
            File.Delete(PhotoStore.LocalFile(old));
        _unsavedPhoto = next;
    }

    [RelayCommand]
    private void SelectToBuy() => Status = ItemStatus.ToBuy;

    [RelayCommand]
    private void SelectOrdered() => Status = ItemStatus.Ordered;

    [RelayCommand]
    private void SelectBought() => Status = ItemStatus.Bought;

    [ObservableProperty]
    public partial PriorityOption? SelectedPriority { get; set; }

    [ObservableProperty]
    public partial bool HasNeededBy { get; set; }

    [ObservableProperty]
    public partial DateTime? NeededBy { get; set; } = DateTime.Today.AddMonths(1);

    [ObservableProperty]
    public partial string Note { get; set; } = string.Empty;

    public string QuantityText => ((int)Quantity).ToString();

    partial void OnQuantityChanged(double value) => OnPropertyChanged(nameof(QuantityText));

    private const int MaxQuantity = 999;

    [RelayCommand]
    private void IncreaseQuantity() => Quantity = Math.Min(MaxQuantity, (int)Quantity + 1);

    [RelayCommand]
    private void DecreaseQuantity() => Quantity = Math.Max(1, (int)Quantity - 1);

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Guid? id = query.TryGetValue("id", out var value) && Guid.TryParse(value?.ToString(), out var parsed)
            ? parsed
            : null;
        LoadCommand.Execute(id);
    }

    [RelayCommand]
    private Task LoadAsync(Guid? id) => RunAsync(async () =>
    {
        var categories = await items.GetCategoriesAsync();
        Categories = categories
            .Select(c => new CategoryOption(c.Id, $"{c.Icon} {c.Name}".Trim(), CategoryPhotos.For(c.Name), c.Icon ?? "📦"))
            .Append(new CategoryOption(null, Strings.Uncategorized))
            .ToList();

        if (id is null)
        {
            _newItemId = Guid.NewGuid();
            PhotoPath = null;
            IsNew = true;
            PageTitle = Strings.NewItemTitle;
            SelectedPriority = Priorities[1];
            SelectedCategory = Categories[0];
            return;
        }

        _original = await items.GetItemAsync(id.Value) ?? throw new AppException(Strings.ItemNotFound);
        IsNew = false;
        PageTitle = Strings.EditItemTitle;
        Name = _original.Name;
        SelectedCategory = Categories.FirstOrDefault(c => c.Id == _original.CategoryId) ?? Categories[^1];
        Quantity = _original.Quantity;
        EstimatedPriceText = _original.EstimatedPrice is { } est ? Money.FormatPlain(est) : string.Empty;
        ActualPriceText = _original.ActualPrice is { } act ? Money.FormatPlain(act) : string.Empty;
        Status = _original.Status;
        BoughtText = _original.BoughtAt is { } at
            ? string.Format(Strings.BoughtOnFormat, at.ToLocalTime().ToString("d MMMM", System.Globalization.CultureInfo.GetCultureInfo("tr-TR")))
            : null;
        SelectedPriority = Priorities.First(p => p.Value == _original.Priority);
        HasNeededBy = _original.NeededBy is not null;
        if (_original.NeededBy is { } date)
            NeededBy = date.ToDateTime(TimeOnly.MinValue);
        Note = _original.Note ?? string.Empty;
        PhotoPath = _original.PhotoPath;
    });

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        var name = Name.Trim();
        if (name.Length == 0)
            throw new AppException(Strings.ItemNameRequired);

        var quantity = (int)Quantity;
        if (quantity < 1)
            throw new AppException(Strings.QuantityInvalid);

        if (!MoneyParser.TryParse(EstimatedPriceText, out var estimated) ||
            !MoneyParser.TryParse(ActualPriceText, out var actual))
            throw new AppException(Strings.PriceInvalid);

        // Düzenlemede eski nesne kopyalanır; böylece oluşturma bilgileri korunur.
        var item = _original ?? new Item { Id = _newItemId };
        item.Name = name;
        item.CategoryId = SelectedCategory?.Id;
        item.Quantity = quantity;
        // Boş kutu = fiyat girilmemiş (0 değil).
        item.EstimatedPrice = string.IsNullOrWhiteSpace(EstimatedPriceText) ? null : estimated;
        item.ActualPrice = string.IsNullOrWhiteSpace(ActualPriceText) ? null : actual;
        item.SetStatus(Status, DateTimeOffset.UtcNow);
        item.Priority = SelectedPriority?.Value ?? ItemPriority.Normal;
        item.NeededBy = HasNeededBy && NeededBy is { } d ? DateOnly.FromDateTime(d) : null;
        item.Note = string.IsNullOrWhiteSpace(Note) ? null : Note.Trim();
        item.PhotoPath = PhotoPath;

        await items.SaveItemAsync(item);
        _unsavedPhoto = null;   // artık kayıtlı
        await navigation.GoBackAsync();
    });

    [RelayCommand]
    private Task GoBackAsync() => navigation.GoBackAsync();

    [RelayCommand]
    private Task DeleteAsync() => RunAsync(async () =>
    {
        if (_original is null)
            return;

        var confirmed = await dialogs.ConfirmAsync(Strings.DeleteItemTitle,
            string.Format(Strings.DeleteItemMessage, _original.Name), Strings.Delete, Strings.Cancel);
        if (!confirmed)
            return;

        await items.DeleteItemAsync(_original.Id);
        await navigation.GoBackAsync();
    });
}
