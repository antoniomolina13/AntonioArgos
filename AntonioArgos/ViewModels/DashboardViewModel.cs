using AntonioArgos.Data;
using AntonioArgos.Models;
using AntonioArgos.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AntonioArgos.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly NoaaService _noaa;
        private readonly NasaService _nasa;
        private readonly EsaSolarService _esa;
        private readonly ArgosDatabase _db;

        public ObservableCollection<KpRecord> Kp { get; } = new();
        public ObservableCollection<Asteroid> Asteroids { get; } = new();
        public ObservableCollection<Alert> Alerts { get; } = new();

        public DashboardViewModel()
        {
            _db = new ArgosDatabase();
            _noaa = new NoaaService(_db);
            _nasa = new NasaService(_db);
            _esa = new EsaSolarService(_db);
        }

        public async Task LoadAsync()
        {
            IsBusy = true;

            await _noaa.ActualizarKpAsync();
            await _nasa.ActualizarAsteroidesAsync();
            await _esa.GuardarAlertasComoLocalesAsync();

            var kpList = await _db.GetKpAsync();
            var astList = await _db.GetAsteroidsAsync();
            var alertList = await _db.GetAlertsAsync(0);

            Kp.Clear();
            foreach (var k in kpList.Take(10))
                Kp.Add(k);

            Asteroids.Clear();
            foreach (var a in astList.Take(10))
                Asteroids.Add(a);

            Alerts.Clear();
            foreach (var al in alertList.Take(5))
                Alerts.Add(al);

            IsBusy = false;
        }
    }

}
