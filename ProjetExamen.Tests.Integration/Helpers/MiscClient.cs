namespace ProjetExamen.Tests.Integration.Helpers
{
    public class MiscClient : BaseClient
    {
        public MiscClient(HttpClient client) : base(client) { }

        public async Task<HttpResponseMessage> GetAnalyticsAsync()
        {
            return await GetAsync("/api/analytics");
        }

        public async Task<HttpResponseMessage> GetAuditLogsAsync()
        {
            return await GetAsync("/api/logs");
        }

        public async Task<HttpResponseMessage> GetPharmacistsAsync()
        {
            return await GetAsync("/api/pharmacists");
        }

        public async Task<HttpResponseMessage> GetMedicationTrackingAsync()
        {
            return await GetAsync("/api/medication-tracking");
        }

        public async Task<HttpResponseMessage> GetPrescriptionAuditsAsync(int prescriptionId)
        {
            return await GetAsync($"/api/prescription-audits/by-prescription/{prescriptionId}");
        }
    }
}
