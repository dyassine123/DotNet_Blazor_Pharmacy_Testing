namespace ProjetExamen.Tests.Integration.Helpers
{
    public class PatientClient : BaseClient
    {
        public PatientClient(HttpClient client) : base(client) { }

        public async Task<HttpResponseMessage> GetAllAsync(int page = 1, int pageSize = 10, string? search = null)
        {
            var url = $"/api/patients?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(search)) url += $"&search={search}";
            return await GetAsync(url);
        }

        public async Task<HttpResponseMessage> CreateAsync(object patientData)
        {
            return await PostAsync("/api/patients", patientData);
        }

        public async Task<HttpResponseMessage> GetPrescriptionsAsync(int patientId)
        {
            return await GetAsync($"/api/patients/{patientId}/prescriptions");
        }
    }
}
