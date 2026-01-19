using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FluentAssertions;
using Newtonsoft.Json;
using Xunit;
using ProjetExamen.Tests.Integration.Helpers;

namespace ProjetExamen.Tests.Integration.SecurityTests
{
    public class AuthSecurityTests : IClassFixture<SecurityWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly SecurityWebApplicationFactory<Program> _factory;

        public AuthSecurityTests(SecurityWebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetExpiringMedications_WithoutToken_ReturnsUnauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/medications/expiring");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
        
        // Note: To test authorized, we need to login. 
        // In Development mode, SeedIdentityDataAsync runs, creating admin@local.com / Admin123!
        [Fact]
        public async Task GetExpiringMedications_WithAdminToken_ReturnsOk()
        {
            // Arrange - Login
            var loginDto = new { email = "admin@local.com", password = "Admin123!" };
            var content = new StringContent(JsonConvert.SerializeObject(loginDto), Encoding.UTF8, "application/json");
            var loginResponse = await _client.PostAsync("/api/Auth/login", content);
            
            loginResponse.EnsureSuccessStatusCode();
            var responseString = await loginResponse.Content.ReadAsStringAsync();
            var tokenResponse = JsonConvert.DeserializeObject<dynamic>(responseString);
            string token = tokenResponse.token;
            
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/medications/expiring");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
