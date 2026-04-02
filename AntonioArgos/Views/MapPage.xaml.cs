using AntonioArgos.ViewModels;
using System.ComponentModel;
using System.Net.NetworkInformation;



namespace AntonioArgos.Views;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel viewModel;

    public MapPage()
    {
        InitializeComponent();
        viewModel = new MapViewModel();
        BindingContext = viewModel;

        viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Cargar HTML
        var html = await FileSystem.OpenAppPackageFileAsync("mapa.html");
        using var reader = new StreamReader(html);
        var htmlContent = reader.ReadToEnd();

        MapaWeb.Source = new HtmlWebViewSource
        {
            Html = htmlContent
        };

        await viewModel.LoadAsync();
    }

    private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MapViewModel.Iss))
        {
            ActualizarMapa();
        }
    }
    private void ActualizarMapa()
    {
        if (viewModel.Iss == null)
            return;

        double lat = viewModel.Iss.Latitude;
        double lon = viewModel.Iss.Longitude;

        // Llamar a la función JavaScript del mapa
        MapaWeb.Eval($"updateISS({lat}, {lon});");
    }


}
