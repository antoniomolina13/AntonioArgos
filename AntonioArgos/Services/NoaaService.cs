using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using AntonioArgos.Data;
using AntonioArgos.Models;

namespace AntonioArgos.Services
{
    
    using Newtonsoft.Json;

    public class NoaaService
    {
        private readonly HttpClient _httpClient = new();
        private readonly ArgosDatabase _db;

        public NoaaService(ArgosDatabase db)
        {
            _db = db;
        }

        public async Task ActualizarKpAsync()
        {
            string url = "https://services.swpc.noaa.gov/json/planetary_k_index_1m.json";

            var json = await _httpClient.GetStringAsync(url);

            var rawList = JsonConvert.DeserializeObject<List<NoaaKpDto>>(json);

            var lista = rawList.Select(x => new KpRecord
            {
                TimeTag = DateTime.Parse(x.time_tag),
                KpIndex = x.kp_index,
                EstimatedKp = x.estimated_kp,
                KpCode = x.kp
            }).ToList();

            await _db.SaveKpAsync(lista);
        }
    }

    public class NoaaKpDto
    {
        public string time_tag { get; set; }
        public int kp_index { get; set; }
        public double estimated_kp { get; set; }
        public string kp { get; set; }
    }

}
