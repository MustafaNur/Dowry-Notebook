using CeyizTakip.App.ViewModels;

namespace CeyizTakip.App.Views;

public partial class JourneyPage : ContentPage
{
    private readonly JourneyViewModel _viewModel;

    public JourneyPage(JourneyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.OnDisappearing();
    }
}
