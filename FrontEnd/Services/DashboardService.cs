
using ProjetExamen.DTOs;
using System.Net.Http.Json;
using FrontEnd.Helpers;
namespace FrontEnd.Services
{
    public class DashboardService
    {
        private readonly HttpClient _http;
        public DashboardService(HttpClient http) { _http = http; }

        public async Task<DashboardDto?> GetAsync(int lowStockThreshold = 10, int topCount = 10)
        {
            var url = $"api/dashboard?lowStockThreshold={lowStockThreshold}&topCount={topCount}";
            return await _http.GetSafeFromJsonAsync<DashboardDto>(url);
        }
    }
}

