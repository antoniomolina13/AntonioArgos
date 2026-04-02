using AntonioArgos.ViewModels;

namespace AntonioArgos.Views;

public partial class SolarPage : ContentPage
{
    private readonly SolarViewModel viewModel;

    public SolarPage()
    {
        InitializeComponent();
        viewModel = new SolarViewModel();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();
    }
}
