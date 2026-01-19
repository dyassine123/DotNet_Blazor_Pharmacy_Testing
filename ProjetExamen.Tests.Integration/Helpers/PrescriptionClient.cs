using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ProjetExamen.Tests.Integration.Helpers
{
    public class PrescriptionClient : BaseClient
    {
        public PrescriptionClient(HttpClient client) : base(client) { }

        public async Task<HttpResponseMessage> GetAllAsync()
        {
            // Calls the public GetAsync wrapper (if you need one, see above) 
            // or directly base.GetAsync if protected. Assuming BaseClient has it.
            return await GetAsync("/api/prescriptions");
        }

        public async Task<HttpResponseMessage> CreateAsync(object prescriptionData)
        {
            // Calls the public PostAsync wrapper (if you need one)
            return await PostAsync("/api/prescriptions", prescriptionData);
        }

        // --- FIX FOR CS1061: Missing PutAsync ---
        public async Task<HttpResponseMessage> PutAsync(string requestUri, object content)
        {
            // If BaseClient does not have a PutAsync, implement it using the HttpClient directly:
            var jsonContent = new StringContent(JsonConvert.SerializeObject(content), Encoding.UTF8, "application/json");

            // Assuming the base class exposes the HttpClient as _client or Client.
            // If BaseClient does not expose it, you may need to add it to BaseClient or access it if protected.
            // This assumes the standard pattern where BaseClient has a protected HttpClient.
            return await Client.PutAsync(requestUri, jsonContent);
        }

        // You might also need these wrappers if your tests call them directly or via GetAllAsync/CreateAsync
        public new async Task<HttpResponseMessage> GetAsync(string requestUri)
        {
            return await base.GetAsync(requestUri);
        }

        public new async Task<HttpResponseMessage> PostAsync(string requestUri, object content)
        {
            return await base.PostAsync(requestUri, content);
        }
    }
}