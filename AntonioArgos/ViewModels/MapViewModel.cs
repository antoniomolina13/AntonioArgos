using AntonioArgos.Data;
using AntonioArgos.Models;
using AntonioArgos.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.ViewModels
{
    public class MapViewModel : BaseViewModel
    {
        private readonly N2yoService _n2yo;
        private readonly ArgosDatabase _db;

        public Satellite Iss { get; set; }

        public MapViewModel()
        {
            _db = new ArgosDatabase();
            _n2yo = new N2yoService(_db);
        }

        public async Task LoadAsync()
        {
            IsBusy = true;

            await _n2yo.ActualizarISSAsync();
            var sats = await _db.GetSatellitesAsync();

            Iss = sats.FirstOrDefault();

            OnPropertyChanged(nameof(Iss));

            IsBusy = false;
        }
    }

}
