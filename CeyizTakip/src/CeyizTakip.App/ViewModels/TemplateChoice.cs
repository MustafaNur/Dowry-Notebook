using System.ComponentModel;
using CeyizTakip.App.Resources.Strings;
using CeyizTakip.Core.Models;
using CeyizTakip.Core.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>Kurulum ekranında hazır listedeki seçilebilir tek bir ürün.</summary>
public sealed partial class TemplateChoice(TemplateCategory category, TemplateItem item) : ObservableObject
{
    public TemplateCategory Category { get; } = category;
    public TemplateItem Item { get; } = item;

    public string Name => Item.Name;
    public string QuantityText => Item.Quantity > 1 ? $"× {Item.Quantity}" : string.Empty;
    public bool HasQuantity => Item.Quantity > 1;
    public bool IsHighPriority => Item.Priority == ItemPriority.High;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    /// <summary>Satırın herhangi bir yerine dokununca seçimi değiştirir.</summary>
    [RelayCommand]
    private void Toggle() => IsSelected = !IsSelected;
}

/// <summary>Kurulum ekranındaki kategori çipi: adı, seçili ürün sayısı ve ürünleri.</summary>
public sealed partial class TemplateCategoryChoice : ObservableObject
{
    public TemplateCategoryChoice(TemplateCategory category, IEnumerable<TemplateChoice> choices)
    {
        Category = category;
        Choices = choices.ToList();
        foreach (var choice in Choices)
            choice.PropertyChanged += OnChoiceChanged;
        SelectedCount = Choices.Count(c => c.IsSelected);
    }

    public TemplateCategory Category { get; }
    public IReadOnlyList<TemplateChoice> Choices { get; }

    /// <summary>"Beyaz Eşya 8": kategori adı ve bu kategoride seçili ürün sayısı.</summary>
    public string ChipText => string.Format(Strings.CategoryChipFormat, Category.Name, SelectedCount);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ChipText))]
    public partial int SelectedCount { get; private set; }

    /// <summary>Şu an listesi gösterilen kategori mi?</summary>
    [ObservableProperty]
    public partial bool IsCurrent { get; set; }

    private void OnChoiceChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TemplateChoice.IsSelected))
            SelectedCount = Choices.Count(c => c.IsSelected);
    }
}
