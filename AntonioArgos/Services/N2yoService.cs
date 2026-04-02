using System;
using System.Collections.Generic;
using System.Text;
using AntonioArgos.Data;
using AntonioArgos.Models;
using Newtonsoft.Json;

namespace AntonioArgos.Services
{
    

    public class N2yoService
    {
        private readonly HttpClient _httpClient = new();
        private readonly ArgosDatabase _db;
        private const string ApiKey = "F7H26Z-2YVJNV-DSRYFB-5PA2";

        public N2yoService(ArgosDatabase db)
        {
            _db = db;
        }

        public async Task ActualizarISSAsync()
        {
            try
            {
                // URL correcta para obtener 1 posición de la ISS
                string url = $"https://api.n2yo.com/rest/v1/satellite/positions/25544/0/0/0/1/&apiKey={ApiKey}";

                var json = await _httpClient.GetStringAsync(url);

                var data = JsonConvert.DeserializeObject<N2yoResponse>(json);

                // ⭐ Protección contra null o lista vacía
                if (data == null || data.positions == null || data.positions.Count == 0)
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "Error",
                        "No se pudo obtener la posición de la ISS.",
                        "OK"
                    );
                    return;
                }

                var pos = data.positions.First();

                var sat = new Satellite
                {
                    SatId = 25544,
                    Name = "ISS",
                    Latitude = pos.satlatitude,
                    Longitude = pos.satlongitude,
                    AltitudeKm = pos.sataltitude,
                    VelocityKmh = pos.satvelocity,
                    Timestamp = DateTime.Now
                };

                await _db.SaveSatellitesAsync(new List<Satellite> { sat });
            }
            catch (Exception ex)
            {
                // ⭐ Evita que la app se cierre si la API falla
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    $"No se pudo actualizar la ISS: {ex.Message}",
                    "OK"
                );
            }
        }
    }

    public class N2yoResponse
    {
        public List<N2yoPosition> positions { get; set; }
    }

    public class N2yoPosition
    {
        public double satlatitude { get; set; }
        public double satlongitude { get; set; }
        public double sataltitude { get; set; }
        public double satvelocity { get; set; }
    }

}
