namespace ProjetExamen.Tests.Integration.Helpers
{
    public class DashboardClient : BaseClient
    {
        public DashboardClient(HttpClient client) : base(client) { }

        public async Task<HttpResponseMessage> GetDashboardAsync(int? lowStockThreshold = null, int? topCount = null)
        {
            var url = "/api/dashboard";
            var queryParams = new List<string>();
            if (lowStockThreshold.HasValue) queryParams.Add($"lowStockThreshold={lowStockThreshold}");
            if (topCount.HasValue) queryParams.Add($"topCount={topCount}");
            
            if (queryParams.Any()) url += "?" + string.Join("&", queryParams);
            return await GetAsync(url);
        }
    }
}
