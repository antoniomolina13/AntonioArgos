using AntonioArgos.Models;
using AntonioArgos.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace AntonioArgos.ViewModels
{
    public class FavoritesViewModel : INotifyPropertyChanged
    {
        private readonly FavoriteService _service;

        public ObservableCollection<Favorite> Favorites { get; set; } = new();

        public ICommand DeleteFavoriteCommand { get; }

        public FavoritesViewModel(FavoriteService service)
        {
            _service = service;

            DeleteFavoriteCommand = new Command<Favorite>(async (fav) =>
            {
                await _service.DeleteFavoriteAsync(fav);
                Favorites.Remove(fav);
            });
        }

        public async Task LoadAsync()
        {
            Favorites.Clear();
            var list = await _service.GetFavoritesAsync();

            foreach (var fav in list)
                Favorites.Add(fav);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
