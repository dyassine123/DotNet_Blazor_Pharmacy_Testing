using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using ProjetExamen.DTOs;
using ProjetExamen.Tests.Integration.Helpers;
using System.Net;
using System.Text;
using Xunit;

namespace ProjetExamen.Tests.Integration.Controllers
{
    public class MedicationIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly MedicationClient _medicationClient;

        public MedicationIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _medicationClient = new MedicationClient(factory.CreateClient());
            _medicationClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task GetAllMedications_ReturnsSuccessAndList()
        {
            // Act
            var response = await _medicationClient.GetAllAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.True(responseString.Trim().StartsWith("["), $"Expected JSON array but got: {responseString}");
        }

        [Fact]
        public async Task GetAllMedications_WithPagination_ReturnsCorrectPage()
        {
            // Act
            var response = await _medicationClient.GetAllAsync(page: 1, pageSize: 5);

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("[", responseString);
        }

        [Fact]
        public async Task GetAllMedications_WithSearch_ReturnsFilteredResults()
        {
            // Act
            var response = await _medicationClient.GetAllAsync(search: "test");

            // Assert
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetLowStockMedications_ReturnsSuccessAndList()
        {
            // Act
            var response = await _medicationClient.GetLowStockAsync(threshold: 10);

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.True(responseString.Trim().StartsWith("["));
        }

        [Fact]
        public async Task CreateMedication_ValidData_ReturnsCreated()
        {
            // Arrange
            var newMedication = new
            {
                Nom = "Test Medication",
                NomGenerique = "Test Generic",
                Fabricant = "Test Pharma",
                DateExpiration = DateTime.Now.AddYears(1),
                Forme = "Comprimé",
                Dosage = "500",
                UnitéDosage = "mg",
                Description = "Test Description",
                Stock = 100,
                ClasseTherapeutique = "Antibiotique"
            };

            // Act
            var response = await _medicationClient.CreateAsync(newMedication);
            var responseString = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK, $"Failed to create medication: {response.StatusCode}. Response: {responseString}");
        }

        [Fact]
        public async Task CreateMedication_InvalidData_ReturnsBadRequest()
        {
            // Arrange - Missing required fields
            var invalidMedication = new { Nom = "" };

            // Act
            var response = await _medicationClient.CreateAsync(invalidMedication);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #region Identification Test Cases (Current Bugs)

        [Fact]
        public async Task AddStock_PreventsNegativeValues()
        {
            // CONFIRMATION: System now rejects negative numbers in AddStock.
            var sabotage = new { quantity = -50, notes = "Sabotage" };
            var response = await _medicationClient.AddStockAsync(1, sabotage);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task RemoveStock_PreventsNegativeValues()
        {
            // CONFIRMATION: RemoveStock with negative is now rejected.
            
            // 1. SETUP
            var newMed = new
            {
                Nom = "Test Med Stock",
                NomGenerique = "Generic",
                Fabricant = "Test Corp",
                DateExpiration = DateTime.Now.AddYears(1),
                Forme = "Pill",
                Dosage = "100",
                UnitéDosage = "mg",
                Description = "Test",
                Stock = 100,
                ClasseTherapeutique = "Test"
            };

            var createRes = await _medicationClient.CreateAsync(newMed);
            var created = JsonConvert.DeserializeObject<dynamic>(await createRes.Content.ReadAsStringAsync());
            int medId = created.id != null ? (int)created.id : (int)created.medicationId;

            // 2. ACT
            var sabotage = new { quantity = -10, notes = "Sabotage via remove" };
            var response = await _medicationClient.PostAsync($"/api/medications/{medId}/remove-stock", sabotage);

            // 3. ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateMedication_PreventsWhitespaceName()
        {
            // CONFIRMATION: System now rejects whitespace names via model validation or explicit check.
            var whitespaceMed = new
            {
                Nom = "   ",
                NomGenerique = "Test",
                Fabricant = "Test",
                DateExpiration = DateTime.Now.AddYears(1),
                Forme = "Test",
                Dosage = "100",
                UnitéDosage = "mg",
                Stock = 10,
                ClasseTherapeutique = "Test"
            };

            var response = await _medicationClient.CreateAsync(whitespaceMed);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #endregion
    }
}
