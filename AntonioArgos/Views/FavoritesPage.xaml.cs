using AntonioArgos.ViewModels;

namespace AntonioArgos.Views
{
    public partial class FavoritesPage : ContentPage
    {
        private readonly FavoritesViewModel viewModel;

        public FavoritesPage(FavoritesViewModel vm)
        {
            InitializeComponent();
            viewModel = vm;
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadAsync();
        }
    }
}
