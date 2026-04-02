using System.Collections.ObjectModel;
using AntonioArgos.Models;
using AntonioArgos.Services;

namespace AntonioArgos.ViewModels
{
    public class AsteroidsViewModel : BaseViewModel
    {
        private readonly AsteroidService _service;

        public ObservableCollection<Asteroid> Asteroids { get; set; } = new();

        public AsteroidsViewModel()
        {
            _service = new AsteroidService();
        }

        public async Task LoadAsync()
        {
            IsBusy = true;

            try
            {
                // 1. Descargar y guardar los asteroides del día
                await _service.ActualizarAsteroidesAsync();

                // 2. Leerlos desde SQLite
                var data = await _service.GetAsteroidsAsync();

                // 3. Cargar en la colección observable
                Asteroids.Clear();
                foreach (var a in data)
                    Asteroids.Add(a);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
