
using ProjetExamen.DTOs;
using System.Net.Http.Json;
using FrontEnd.Helpers;
namespace FrontEnd.Services
{
    public class AnalyticsService
    {
        private readonly HttpClient _http;

        public AnalyticsService(HttpClient http)
        {
            _http = http;
        }

        public async Task<PharmacyAnalyticsDto?> GetAnalyticsAsync()
        {
            return await _http.GetSafeFromJsonAsync<PharmacyAnalyticsDto>("api/analytics");
        }
    }

}
