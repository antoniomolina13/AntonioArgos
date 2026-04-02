using AntonioArgos.Data;
using AntonioArgos.Models;
using AntonioArgos.Models.ESA;
using Newtonsoft.Json;

namespace AntonioArgos.Services
{
    public class EsaSolarService
    {
        private readonly HttpClient _httpClient = new();
        private readonly ArgosDatabase _db;

        // API real y funcional de alertas solares
        private const string AlertsUrl = "https://services.swpc.noaa.gov/products/alerts.json";

        public EsaSolarService(ArgosDatabase db)
        {
            _db = db;
        }

        public async Task<List<EsaAlert>> ObtenerAlertasAsync()
        {
            try
            {
                var json = await _httpClient.GetStringAsync(AlertsUrl);

                // NOAA devuelve una matriz de matrices
                var raw = JsonConvert.DeserializeObject<List<List<string>>>(json);

                if (raw == null || raw.Count <= 1)
                    return new List<EsaAlert>();

                // Saltamos la primera fila (cabecera)
                return raw.Skip(1).Select(a => new EsaAlert
                {
                    issued = a[0],
                    type = a[1],
                    message = a[2]
                }).ToList();
            }
            catch
            {
                return new List<EsaAlert>();
            }
        }

        public async Task GuardarAlertasComoLocalesAsync()
        {
            var alerts = await ObtenerAlertasAsync();

            foreach (var alert in alerts)
            {
                await _db.SaveAlertAsync(new Alert
                {
                    UserId = 0, // alertas globales
                    Message = alert.message,
                    Date = DateTime.Parse(alert.issued)
                });
            }
        }
    }
}
