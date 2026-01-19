using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using ProjetExamen.Tests.Integration.Helpers;
using Xunit;
using System.Text;

namespace ProjetExamen.Tests.Integration.Controllers
{
    public class DashboardIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly DashboardClient _dashboardClient;

        public DashboardIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _dashboardClient = new DashboardClient(factory.CreateClient());
            _dashboardClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task GetDashboard_ReturnsSuccess()
        {
            // Act
            var response = await _dashboardClient.GetDashboardAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("{", responseString);
        }

        [Fact]
        public async Task GetDashboard_WithParameters_ReturnsSuccess()
        {
            // Act
            var response = await _dashboardClient.GetDashboardAsync(lowStockThreshold: 5, topCount: 5);

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("{", responseString);
        }
    }
}
