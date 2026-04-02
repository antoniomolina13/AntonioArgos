using AntonioArgos.Data;
using AntonioArgos.Models;
using AntonioArgos.Models.NASA;
using Newtonsoft.Json;
using System.Globalization;

namespace AntonioArgos.Services
{
    public class AsteroidService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly ArgosDatabase _db = new ArgosDatabase();

        public AsteroidService()
        {
        }

        public async Task ActualizarAsteroidesAsync()
        {
            string start = DateTime.Now.ToString("yyyy-MM-dd");
            string end = start;

            string url = $"https://api.nasa.gov/neo/rest/v1/feed?start_date={start}&end_date={end}&api_key={Constants.ApiKey}";


            var json = await _httpClient.GetStringAsync(url);

            var root = JsonConvert.DeserializeObject<NasaNeoRoot>(json);

            var lista = new List<Asteroid>();

            foreach (var day in root.near_earth_objects)
            {
                foreach (var neo in day.Value)
                {
                    var approach = neo.close_approach_data.FirstOrDefault();
                    var diam = neo.estimated_diameter.meters;

                    lista.Add(new Asteroid
                    {
                        NeoId = neo.id,
                        Name = neo.name,
                        DiameterMin = diam.estimated_diameter_min,
                        DiameterMax = diam.estimated_diameter_max,
                        VelocityKms = double.Parse(approach.relative_velocity.kilometers_per_second, CultureInfo.InvariantCulture),
                        MissDistanceKm = double.Parse(approach.miss_distance.kilometers, CultureInfo.InvariantCulture),
                        CloseApproachDate = DateTime.Parse(approach.close_approach_date)
                    });
                }
            }

            await _db.SaveAsteroidsAsync(lista);
        }

        public async Task<List<Asteroid>> GetAsteroidsAsync()
        {
            return await _db.GetAsteroidsAsync();
        }
        public Task<int> SaveFavoriteAsync(Favorite fav)
        {
            return _db.SaveFavoriteAsync(fav);
        }

    }
}
