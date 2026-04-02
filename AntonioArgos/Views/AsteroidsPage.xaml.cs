using AntonioArgos.Models;
using AntonioArgos.Services;
using AntonioArgos.ViewModels;

namespace AntonioArgos.Views
{
    public partial class AsteroidsPage : ContentPage
    {
        private readonly AsteroidsViewModel viewModel;
        private readonly AsteroidService _service = new AsteroidService();

        public AsteroidsPage()
        {
            InitializeComponent();
            viewModel = new AsteroidsViewModel();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadAsync();
        }

        private async void OnAddFavoriteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var asteroide = button.BindingContext as Asteroid;

            if (asteroide == null)
                return;

            var fav = new Favorite
            {
                UserId = 0,
                ApiId = asteroide.NeoId,
                Type = "Asteroide"
            };

            await _service.SaveFavoriteAsync(fav);

            await DisplayAlert("Favorito", $"{asteroide.Name} añadido a favoritos", "OK");
        }
    }
}
