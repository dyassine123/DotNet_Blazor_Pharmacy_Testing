using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using ProjetExamen.Tests.Integration.Helpers;
using System.Net;
using System.Text;
using Xunit;

namespace ProjetExamen.Tests.Integration.Controllers
{
    public class AdditionalControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly MiscClient _miscClient;

        public AdditionalControllerIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _miscClient = new MiscClient(factory.CreateClient());
            _miscClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task GetAnalytics_ReturnsSuccess()
        {
            // Act
            var response = await _miscClient.GetAnalyticsAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("topMedications", responseString);
        }

        [Fact]
        public async Task GetAuditLogs_ReturnsSuccess()
        {
            // Act
            var response = await _miscClient.GetAuditLogsAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("items", responseString);
        }

        [Fact]
        public async Task GetPharmacists_ReturnsSuccess()
        {
            // Act - Route is api/pharmacists
            var response = await _miscClient.GetPharmacistsAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.True(responseString.Trim().StartsWith("["));
        }

        [Fact]
        public async Task GetMedicationTracking_ReturnsSuccess()
        {
            // Act
            var response = await _miscClient.GetMedicationTrackingAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.True(responseString.Trim().StartsWith("["));
        }

        [Fact]
        public async Task GetPrescriptionAudits_ReturnsSuccess()
        {
            // Act 
            var response = await _miscClient.GetPrescriptionAuditsAsync(1);

            // Assert
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.NoContent);
        }
    }
}
