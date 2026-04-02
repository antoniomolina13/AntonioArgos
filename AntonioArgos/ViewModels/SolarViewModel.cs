using AntonioArgos.Data;
using AntonioArgos.Models;
using AntonioArgos.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AntonioArgos.ViewModels
{
    public class SolarViewModel : BaseViewModel
    {
        private readonly NoaaService _noaa;
        private readonly EsaSolarService _esa;
        private readonly ArgosDatabase _db;

        public ObservableCollection<KpRecord> Kp { get; } = new();
        public ObservableCollection<Alert> Alerts { get; } = new();
        public ObservableCollection<KpItem> KpCards { get; set; } = new();



        public SolarViewModel()
        {
            _db = new ArgosDatabase();
            _noaa = new NoaaService(_db);
            _esa = new EsaSolarService(_db);
        }

        public async Task LoadAsync()
        {
            IsBusy = true;

            await _noaa.ActualizarKpAsync();
            await _esa.GuardarAlertasComoLocalesAsync();

            var kpList = await _db.GetKpAsync();
            var alertList = await _db.GetAlertsAsync(0);

            Kp.Clear();
            foreach (var k in kpList)
                Kp.Add(k);

            Alerts.Clear();
            foreach (var a in alertList)
                Alerts.Add(a);

            IsBusy = false;
        }
        public void LoadKpCards(List<int> kpValues)
        {
            KpCards.Clear();

            foreach (var kp in kpValues)
            {
                KpCards.Add(new KpItem
                {
                    Value = kp,
                    Description = GetDescription(kp),
                    Color = GetColor(kp)
                });
            }
        }
        private string GetDescription(int kp)
        {
            if (kp <= 3) return "Tranquilo";
            if (kp <= 5) return "Inestable";
            return "Tormenta";
        }

        private Color GetColor(int kp)
        {
            if (kp <= 3) return Colors.Green;
            if (kp <= 5) return Colors.Goldenrod;
            return Colors.Red;
        }


    }

}
