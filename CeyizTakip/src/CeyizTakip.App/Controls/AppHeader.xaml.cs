namespace CeyizTakip.App.Controls;

/// <summary>Sekmelerin ortak başlığı: uygulama adı ve çiftin adı.</summary>
public partial class AppHeader : ContentView
{
    public static readonly BindableProperty CoupleNameProperty = BindableProperty.Create(
        nameof(CoupleName), typeof(string), typeof(AppHeader), string.Empty,
        propertyChanged: (b, _, _) => ((AppHeader)b).OnPropertyChanged(nameof(HasCoupleName)));

    public AppHeader() => InitializeComponent();

    public string CoupleName
    {
        get => (string)GetValue(CoupleNameProperty);
        set => SetValue(CoupleNameProperty, value);
    }

    public bool HasCoupleName => !string.IsNullOrWhiteSpace(CoupleName);
}
