using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace ProjetExamen.Tests.Integration.Helpers
{
    public abstract class BaseClient
    {
        protected readonly HttpClient Client;

        protected BaseClient(HttpClient client)
        {
            Client = client;
        }

        public async Task AuthenticateAsync(string email, string password)
        {
            var loginDto = new { email = email, password = password };
            var content = new StringContent(JsonConvert.SerializeObject(loginDto), Encoding.UTF8, "application/json");
            var response = await Client.PostAsync("/api/Auth/login", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonConvert.DeserializeObject<dynamic>(responseString);
                string token = tokenResponse.token;
                Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        protected async Task<HttpResponseMessage> GetAsync(string url) => await Client.GetAsync(url);

        protected async Task<HttpResponseMessage> PostAsync(string url, object data)
        {
            var content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
            return await Client.PostAsync(url, content);
        }
    }
}
