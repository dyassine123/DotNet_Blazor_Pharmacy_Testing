using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ProjetExamen.Tests.Integration.Helpers
{
    public class MedicationClient : BaseClient
    {
        public MedicationClient(HttpClient client) : base(client) { }

        public async Task<HttpResponseMessage> GetAllAsync(int? page = null, int? pageSize = null, string? search = null)
        {
            var url = "/api/medications";
            var queryParams = new List<string>();
            if (page.HasValue) queryParams.Add($"page={page}");
            if (pageSize.HasValue) queryParams.Add($"pageSize={pageSize}");
            if (!string.IsNullOrEmpty(search)) queryParams.Add($"search={search}");

            if (queryParams.Any()) url += "?" + string.Join("&", queryParams);
            // Calls the public GetAsync wrapper defined below
            return await GetAsync(url);
        }

        public async Task<HttpResponseMessage> GetLowStockAsync(int threshold = 10)
        {
            // Calls the public GetAsync wrapper defined below
            return await GetAsync($"/api/medications/low-stock?threshold={threshold}");
        }

        public async Task<HttpResponseMessage> CreateAsync(object medicationData)
        {
            // Calls the public PostAsync wrapper defined below
            return await PostAsync("/api/medications", medicationData);
        }

        public async Task<HttpResponseMessage> AddStockAsync(int id, object stockData)
        {
            // Calls the public PostAsync wrapper defined below
            return await PostAsync($"/api/medications/{id}/add-stock", stockData);
        }

        public async Task<HttpResponseMessage> GetAsync(string requestUri)
        {
            return await base.GetAsync(requestUri);
        }

        public new async Task<HttpResponseMessage> PostAsync(string requestUri, object content)
        {
            return await base.PostAsync(requestUri, content);
        }
    }
}