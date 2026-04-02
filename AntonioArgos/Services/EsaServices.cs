using AntonioArgos.Data;
using AntonioArgos.Models;
using AntonioArgos.Models.ESA;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;

namespace AntonioArgos.Services
{
    public class EsaServices
    {
        private readonly EsaSolarService _solarService;

        public EsaServices(EsaSolarService solarService)
        {
            _solarService = solarService;
        }

        public Task<List<EsaAlert>> ObtenerAlertasSolaresAsync()
        {
            return _solarService.ObtenerAlertasAsync();
        }
    }
}
