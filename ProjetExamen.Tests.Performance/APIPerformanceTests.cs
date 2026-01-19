using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using Newtonsoft.Json;
using System.Text;
using ProjetExamen.Tests.Integration.Helpers;

namespace ProjetExamen.Tests.Performance
{
    public class APIPerformanceTests : IClassFixture<PerformanceHelper<Program>>
    {
        private readonly PatientClient _patientClient;
        private readonly MedicationClient _medicationClient;
        private readonly PrescriptionClient _prescriptionClient;
        private readonly DashboardClient _dashboardClient;

        public APIPerformanceTests(PerformanceHelper<Program> factory)
        {
            var client = factory.CreateClient();
            _patientClient = new PatientClient(client);
            _medicationClient = new MedicationClient(client);
            _prescriptionClient = new PrescriptionClient(client);
            _dashboardClient = new DashboardClient(client);
            
            // Authenticate once using any client (shares the HttpClient)
            _patientClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task GetMedications_ResponseTime_Under500ms()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _medicationClient.GetAllAsync();

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, "Medications API should respond within 500ms");
        }

        [Fact]
        public async Task GetPatients_ResponseTime_Under500ms()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _patientClient.GetAllAsync();

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, "Patients API should respond within 500ms");
        }

        [Fact]
        public async Task GetPrescriptions_ResponseTime_Under500ms()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _prescriptionClient.GetAllAsync();

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, "Prescriptions API should respond within 500ms");
        }

        [Fact]
        public async Task GetDashboard_ResponseTime_Under1Second()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _dashboardClient.GetDashboardAsync();

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000, "Dashboard should load within 1 second");
        }

        [Fact]
        public async Task LoginEndpoint_ResponseTime_Under300ms()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act - Authenticate again to measure login response time
            await _patientClient.AuthenticateAsync("admin@local.com", "Admin123!");

            // Assert
            stopwatch.Stop();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(300, "Login should complete within 300ms");
        }

        [Fact]
        public async Task GetLowStockMedications_ResponseTime_Under500ms()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _medicationClient.GetLowStockAsync();

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(500, "Low stock query should respond within 500ms");
        }

        [Fact]
        public async Task ConcurrentRequests_HandleLoad_Successfully()
        {
            // Arrange
            var tasks = new List<Task<HttpResponseMessage>>();
            var stopwatch = Stopwatch.StartNew();

            // Act - Send 5 concurrent requests
            for (int i = 0; i < 5; i++)
            {
                tasks.Add(_medicationClient.GetAllAsync());
            }
            var responses = await Task.WhenAll(tasks);

            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(3000, "5 concurrent requests should complete within 3 seconds");
        }
    }
}
